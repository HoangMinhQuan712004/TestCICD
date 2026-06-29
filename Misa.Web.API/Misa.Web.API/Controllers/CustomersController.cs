using Microsoft.AspNetCore.Mvc;
using MISA.Web06.BL.Interface;
using Misa.Web.API.Model;

namespace Misa.Web.API.Controllers
{
    /// <summary>
    /// Controller quan ly endpoint cho Customer.
    /// Ke thua BaseController de dung lai cac endpoint GET co ban (nhu phan trang, filter, search).
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : BaseController<Customer>
    {
        /// <summary>
        /// Inject BL roi truyen cho base controller.
        /// Su dung BaseBL de tai su dung toan bo nghiep vu dung chung.
        /// </summary>
        public CustomersController(IBaseBL<Customer> baseBL) : base(baseBL)
        {
        }

        /// <summary>
        /// Endpoint tao moi khach hang.
        /// Validation input duoc xu ly tu dong boi ApiController + DataAnnotations tu model Customer.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Customer customer)
        {
            var newId = await _baseBL.Create(customer);
            return CreatedAtAction(nameof(GetById), new { id = newId }, new { customerId = newId });
        }

        /// <summary>
        /// Endpoint cap nhat khach hang theo id.
        /// Co check id URL va id trong body de tranh cap nhat nham du lieu.
        /// </summary>
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] Customer customer)
        {
            if (customer.CustomerId != Guid.Empty && customer.CustomerId != id)
            {
                return BadRequest(new
                {
                    userMsg = "CustomerId trong body khong khop voi id tren URL.",
                    traceId = HttpContext.TraceIdentifier
                });
            }

            var updated = await _baseBL.Update(id, customer);
            if (!updated)
            {
                return NotFound(new
                {
                    userMsg = "Khong tim thay khach hang de cap nhat.",
                    traceId = HttpContext.TraceIdentifier
                });
            }

            return Ok(new { message = "Cap nhat khach hang thanh cong." });
        }

        /// <summary>
        /// Endpoint xoa khach hang theo id.
        /// </summary>
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _baseBL.Delete(id);
            if (!deleted)
            {
                return NotFound(new
                {
                    userMsg = "Khong tim thay khach hang de xoa.",
                    traceId = HttpContext.TraceIdentifier
                });
            }

            return NoContent();
        }
    }
}
