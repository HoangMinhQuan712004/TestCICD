using Microsoft.AspNetCore.Mvc;
using MISA.Web06.BL.Interface;
using Misa.Web.API.Model;

namespace Misa.Web.API.Controllers
{
    /// <summary>
    /// Controller quan ly endpoint cho Employee.
    /// Ke thua BaseController de dung lai cac endpoint GET co ban.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class Employeescontroller : BaseController<Employee>
    {
        /// <summary>
        /// Inject BL roi truyen cho base controller.
        /// </summary>
        public Employeescontroller(IBaseBL<Employee> baseBL) : base(baseBL)
        {
        }

        /// <summary>
        /// Endpoint tao moi nhan vien.
        /// Validation input duoc xu ly tu dong boi ApiController + DataAnnotations.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Employee employee)
        {
            var newId = await _baseBL.Create(employee);
            return CreatedAtAction(nameof(GetById), new { id = newId }, new { employeeId = newId });
        }

        /// <summary>
        /// Endpoint cap nhat nhan vien theo id.
        /// Co check id URL va id trong body de tranh cap nhat nham du lieu.
        /// </summary>
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] Employee employee)
        {
            if (employee.EmployeeId != Guid.Empty && employee.EmployeeId != id)
            {
                return BadRequest(new
                {
                    userMsg = "EmployeeId trong body khong khop voi id tren URL.",
                    traceId = HttpContext.TraceIdentifier
                });
            }

            var updated = await _baseBL.Update(id, employee);
            if (!updated)
            {
                return NotFound(new
                {
                    userMsg = "Khong tim thay nhan vien de cap nhat.",
                    traceId = HttpContext.TraceIdentifier
                });
            }

            return Ok(new { message = "Cap nhat nhan vien thanh cong." });
        }

        /// <summary>
        /// Endpoint xoa nhan vien theo id.
        /// </summary>
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _baseBL.Delete(id);
            if (!deleted)
            {
                return NotFound(new
                {
                    userMsg = "Khong tim thay nhan vien de xoa.",
                    traceId = HttpContext.TraceIdentifier
                });
            }

            return NoContent();
        }
    }
}
