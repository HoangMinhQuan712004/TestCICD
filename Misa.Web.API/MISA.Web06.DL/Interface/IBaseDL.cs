using MISA.Web06.Common.Base;
using MISA.Web06.Common.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Web06.DL.Interface
{
    /// <summary>
    /// Interface base cho tang Data Layer.
    /// Dinh nghia CRUD dung chung cho entity.
    /// </summary>
    public interface IBaseDL<T> where T : class
    {
        Task<IEnumerable<T>> GetAll();
        Task<T?> GetById(Guid id);
        Task<Guid> Create(T entity);
        Task<bool> Update(Guid id, T entity);
        Task<bool> Delete(Guid id);
        Task<bool> HasDuplicate(T entity, Guid? excludeId = null);

        /// <summary>
        /// Lọc theo text và phân trang.
        /// Tự động detect property có [Searchable] để build câu LIKE.
        /// Dictionary columnFilters để build câu AND.
        /// </summary>
        Task<PagedResult<T>> GetPaged(string? searchText, Dictionary<string, string>? columnFilters, int page, int pageSize);
        
        /// <summary>Xóa nhiều bản ghi.</summary>
        Task<int> BulkDelete(List<Guid> ids);

        /// <summary>Cập nhật trạng thái (bool) cho nhiều bản ghi.</summary>
        Task<int> BulkUpdateStatus(List<Guid> ids, bool status);
    }
}
