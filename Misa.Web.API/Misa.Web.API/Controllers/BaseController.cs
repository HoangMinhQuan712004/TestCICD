using Microsoft.AspNetCore.Mvc;
using MISA.Web06.BL.Interface;

namespace Misa.Web.API.Controllers
{
    /// <summary>
    /// Base controller generic cung cap cac endpoint dung chung (GetAll, GetById)
    /// cho cac entity.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class BaseController<T> : ControllerBase where T : class
    {
        protected readonly IBaseBL<T> _baseBL;

        /// <summary>
        /// Lay danh sach ban ghi theo entity type T.
        /// Ten bang duoc suy ra theo quy uoc: {TypeName}s.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll() 
        {
            var data = await _baseBL.GetAll();
            return Ok(data);
        }

        /// <summary>
        /// Constructor nhan BL.
        /// </summary>
        public BaseController(IBaseBL<T> baseBL)
        {
            _baseBL = baseBL;
        }

        /// <summary>
        /// Lay chi tiet 1 ban ghi theo id (GUID).
        /// Neu khong tim thay thi tra 404.
        /// </summary>
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var entity = await _baseBL.GetById(id);

            if (entity is null)
            {
                return NotFound();
            }

            return Ok(entity);
        }

        /// <summary>
        /// Lọc và phân trang. Dùng chung cho mọi entity kế thừa.
        /// GET /api/{entity}/paged?searchText=nguyen&columnFilters[Gender]=1&page=1&pageSize=10
        /// </summary>
        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged(
            [FromQuery] string? searchText,
            [FromQuery] Dictionary<string, string>? columnFilters,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            if (pageSize > 100) pageSize = 100;
            var result = await _baseBL.GetPaged(searchText, columnFilters, page, pageSize);
            return Ok(result);
        }

    }
}