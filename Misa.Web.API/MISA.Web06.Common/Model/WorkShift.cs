using MISA.Web06.Common.Attribute;
using MISA.Web06.Common.Base;
using MISA.Web06.Common.Enums;
using System.ComponentModel.DataAnnotations;

namespace Misa.Web.API.Model
{
    /// <summary>
    /// Model Ca làm việc — dùng chung cho API/BL/DL.
    /// Convention: Table = WorkShifts, PK = WorkShiftId.
    /// </summary>
    [Configtable("WorkShifts")]
    public class WorkShift : BaseEntity
    {
        /// <summary>Khóa chính.</summary>
        public Guid WorkShiftId { get; set; }

        /// <summary>Mã ca — bắt buộc, tối đa 20 ký tự, unique.</summary>
        [Searchable]
        [CheckDuplicate]
        [Required()]
        [StringLength(20)]
        public string ShiftCode { get; set; } = string.Empty;

        /// <summary>Tên ca — bắt buộc, tối đa 50 ký tự.</summary>
        [Searchable]
        [Required()]
        [StringLength(50)]
        public string ShiftName { get; set; } = string.Empty;

        /// <summary>Giờ vào ca — bắt buộc.</summary>
        [Required()]
        public TimeOnly StartTime { get; set; }

        /// <summary>Giờ hết ca — bắt buộc.</summary>
        [Required()]
        public TimeOnly EndTime { get; set; }

        /// <summary>Bắt đầu nghỉ giữa ca.</summary>
        public TimeOnly? BreakStartTime { get; set; }

        /// <summary>Kết thúc nghỉ giữa ca.</summary>
        public TimeOnly? BreakEndTime { get; set; }

        /// <summary>Thời gian làm việc (giờ) — tự tính.</summary>
        public double? WorkingHours { get; set; }

        /// <summary>Thời gian nghỉ giữa ca (giờ) — tự tính.</summary>
        public double? BreakHours { get; set; }

        /// <summary>Mô tả ca làm việc.</summary>
        [StringLength(255)]
        public string? Description { get; set; }

        /// <summary>
        /// Trạng thái: true = đang áp dụng, false = ngừng áp dụng.
        /// DB lưu dạng boolean. Dùng enum <see cref="WorkShiftStatus"/> để code rõ nghĩa.
        /// </summary>
        public bool Status { get; set; } = true;

        // Audit fields (CreatedDate, CreatedBy, ModifiedDate, ModifiedBy) được kế thừa từ BaseEntity.
    }

    /// <summary>DTO cho bulk status request.</summary>
    public class BulkStatusRequest
    {
        public List<Guid> Ids { get; set; } = new();
        /// <summary>true = áp dụng, false = ngừng áp dụng.</summary>
        public bool Status { get; set; }
    }
}
