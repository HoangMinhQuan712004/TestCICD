using MISA.Web06.Common.Model;

namespace MISA.Web06.BL.Interface
{
    /// <summary>
    /// Interface base cho tầng Business Logic.
    /// Định nghĩa CRUD + phân trang + xóa hàng loạt dùng chung cho mọi entity.
    /// </summary>
    public interface IBaseBL<T> where T : class
    {
        Task<IEnumerable<T>> GetAll();
        Task<T?> GetById(Guid id);
        Task<Guid> Create(T entity);
        Task<bool> Update(Guid id, T entity);
        Task<bool> Delete(Guid id);

        /// <summary>Lọc theo text và phân trang. Chuyển tiếp xuống DL.</summary>
        Task<PagedResult<T>> GetPaged(string? searchText, Dictionary<string, string>? columnFilters, int page, int pageSize);

        /// <summary>
        /// Xóa đồng thời nhiều bản ghi theo danh sách ID.
        /// Được implement sẵn trong BaseBL; entity cụ thể không cần override.
        /// </summary>
        Task<int> BulkDelete(List<Guid> ids);
    }
}
