using Misa.Web.API.Model;
using Microsoft.AspNetCore.Mvc;
using MISA.Web06.BL.Interface;
using MISA.Web06.Common;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace Misa.Web.API.Controllers
{
    /// <summary>
    /// Controller cho Ca làm việc.
    /// Kế thừa BaseController — tái dùng GetAll, GetById, GetPaged, BulkDelete từ base.
    /// Bổ sung Create, Update, Delete, BulkStatus (nghiệp vụ WorkShift cụ thể), Export.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class WorkShiftsController : BaseController<WorkShift>
    {
        // Dùng IWorkShiftBL để truy cập BulkUpdateStatus (nghiệp vụ riêng của WorkShift).
        // Các thao tác còn lại dùng _baseBL kế thừa từ BaseController.
        private readonly IWorkShiftBL _workShiftBL;

        public WorkShiftsController(IWorkShiftBL workShiftBL) : base(workShiftBL)
        {
            _workShiftBL = workShiftBL;
        }

        /// <summary>POST /api/WorkShifts — Tạo mới ca làm việc.</summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] WorkShift workShift)
        {
            var newId = await _baseBL.Create(workShift);
            return CreatedAtAction(nameof(GetById), new { id = newId }, new { workShiftId = newId });
        }

        /// <summary>PUT /api/WorkShifts/{id} — Cập nhật ca làm việc.</summary>
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] WorkShift workShift)
        {
            if (workShift.WorkShiftId != Guid.Empty && workShift.WorkShiftId != id)
            {
                return BadRequest(new
                {
                    userMsg = Resource1.WorkShift_IdMismatch,
                    traceId = HttpContext.TraceIdentifier
                });
            }

            var updated = await _baseBL.Update(id, workShift);
            if (!updated)
            {
                return NotFound(new
                {
                    userMsg = Resource1.WorkShift_NotFoundForUpdate,
                    traceId = HttpContext.TraceIdentifier
                });
            }

            return Ok(new { message = Resource1.WorkShift_UpdateSuccess });
        }

        /// <summary>DELETE /api/WorkShifts/{id} — Xóa ca làm việc.</summary>
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _baseBL.Delete(id);
            if (!deleted)
            {
                return NotFound(new
                {
                    userMsg = Resource1.WorkShift_NotFoundForDelete,
                    traceId = HttpContext.TraceIdentifier
                });
            }

            return NoContent();
        }

        /// <summary>
        /// POST /api/WorkShifts/bulk-delete — Xóa đồng thời nhiều ca.
        /// Dùng _baseBL.BulkDelete (implement sẵn trong BaseBL, dùng chung cho mọi entity).
        /// </summary>
        [HttpPost("bulk-delete")]
        public async Task<IActionResult> BulkDelete([FromBody] List<Guid> ids)
        {
            if (ids == null || ids.Count == 0)
                return BadRequest(new { userMsg = Resource1.Common_InvalidIdList });

            var count = await _baseBL.BulkDelete(ids);
            return Ok(new { deleted = count, message = string.Format(Resource1.WorkShift_BulkDeleteSuccess, count) });
        }

        /// <summary>
        /// POST /api/WorkShifts/bulk-status — Cập nhật trạng thái đồng thời nhiều ca.
        /// Dùng _workShiftBL.BulkUpdateStatus vì đây là nghiệp vụ riêng (Status kiểu bool).
        /// </summary>
        [HttpPost("bulk-status")]
        public async Task<IActionResult> BulkStatus([FromBody] BulkStatusRequest request)
        {
            if (request.Ids == null || request.Ids.Count == 0)
                return BadRequest(new { userMsg = Resource1.Common_InvalidIdList });

            var count = await _workShiftBL.BulkUpdateStatus(request.Ids, request.Status);
            var message = request.Status
                ? string.Format(Resource1.WorkShift_BulkApplySuccess, count)
                : string.Format(Resource1.WorkShift_BulkStopSuccess, count);
            return Ok(new { updated = count, message });
        }

        /// <summary>
        /// GET /api/WorkShifts/export — Xuất toàn bộ ca làm việc (theo bộ lọc hiện tại) ra file Excel.
        /// Dùng EPPlus để tạo file; giới hạn tối đa 100.000 bản ghi mỗi lần xuất.
        /// </summary>
        [HttpGet("export")]
        public async Task<IActionResult> ExportExcel(
            [FromQuery] string? searchText,
            [FromQuery] Dictionary<string, string>? columnFilters)
        {
            var result = await _baseBL.GetPaged(searchText, columnFilters, 1, 100000);
            var data = result.Data;

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add(Resource1.WorkShift_ExportSheetName);

                string[] headers = {
                    Resource1.WorkShift_ExportHeader_ShiftCode,
                    Resource1.WorkShift_ExportHeader_ShiftName,
                    Resource1.WorkShift_ExportHeader_StartTime,
                    Resource1.WorkShift_ExportHeader_EndTime,
                    Resource1.WorkShift_ExportHeader_BreakStartTime,
                    Resource1.WorkShift_ExportHeader_BreakEndTime,
                    Resource1.WorkShift_ExportHeader_WorkingHours,
                    Resource1.WorkShift_ExportHeader_BreakHours,
                    Resource1.WorkShift_ExportHeader_Description,
                    Resource1.WorkShift_ExportHeader_Status,
                    Resource1.WorkShift_ExportHeader_CreatedDate,
                    Resource1.WorkShift_ExportHeader_CreatedBy,
                    Resource1.WorkShift_ExportHeader_ModifiedDate,
                    Resource1.WorkShift_ExportHeader_ModifiedBy,
                };
                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cells[1, i + 1].Value = headers[i];
                    worksheet.Cells[1, i + 1].Style.Font.Bold = true;
                    worksheet.Cells[1, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    worksheet.Cells[1, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    worksheet.Cells[1, i + 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                }

                int row = 2;
                foreach (var item in data)
                {
                    worksheet.Cells[row, 1].Value  = item.ShiftCode;
                    worksheet.Cells[row, 2].Value  = item.ShiftName;
                    worksheet.Cells[row, 3].Value  = item.StartTime.ToString("HH:mm");
                    worksheet.Cells[row, 4].Value  = item.EndTime.ToString("HH:mm");
                    worksheet.Cells[row, 5].Value  = item.BreakStartTime?.ToString("HH:mm");
                    worksheet.Cells[row, 6].Value  = item.BreakEndTime?.ToString("HH:mm");
                    worksheet.Cells[row, 7].Value  = item.WorkingHours;
                    worksheet.Cells[row, 8].Value  = item.BreakHours;
                    worksheet.Cells[row, 9].Value  = item.Description;
                    worksheet.Cells[row, 10].Value = item.Status ? Resource1.WorkShift_StatusActive : Resource1.WorkShift_StatusInactive;
                    worksheet.Cells[row, 11].Value = item.CreatedDate.ToString("dd/MM/yyyy HH:mm");
                    worksheet.Cells[row, 12].Value = item.CreatedBy;
                    worksheet.Cells[row, 13].Value = item.ModifiedDate.ToString("dd/MM/yyyy HH:mm");
                    worksheet.Cells[row, 14].Value = item.ModifiedBy;

                    for (int i = 1; i <= headers.Length; i++)
                        worksheet.Cells[row, i].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    row++;
                }

                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", Resource1.WorkShift_ExportFileName);
            }
        }
    }
}
