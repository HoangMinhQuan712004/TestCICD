using MISA.Web06.BL.Interface;
using MISA.Web06.Common;
using MISA.Web06.Common.Base;
using MISA.Web06.Common.Model;
using MISA.Web06.DL.Interface;

namespace MISA.Web06.BL.Base
{
    /// <summary>
    /// Base implementation cho tầng BL.
    /// Cung cấp CRUD + duplicate validation + xóa hàng loạt + gán audit fields dùng chung.
    /// Subclass override Create/Update để thêm business logic riêng.
    /// </summary>
    public class BaseBL<T> : IBaseBL<T> where T : class
    {
        protected readonly IBaseDL<T> _baseDL;

        public BaseBL(IBaseDL<T> baseDL)
        {
            _baseDL = baseDL;
        }

        /// <summary>Lấy toàn bộ danh sách bản ghi.</summary>
        public Task<IEnumerable<T>> GetAll() => _baseDL.GetAll();

        /// <summary>Lấy chi tiết 1 bản ghi theo id.</summary>
        public Task<T?> GetById(Guid id) => _baseDL.GetById(id);

        /// <summary>
        /// Tạo mới bản ghi. Kiểm tra trùng (HasDuplicate) trước khi lưu.
        /// Throws <see cref="InvalidOperationException"/> nếu dữ liệu trùng.
        /// </summary>
        public Task<Guid> Create(T entity) => CreateWithDuplicateValidation(entity);

        /// <summary>
        /// Cập nhật bản ghi. Kiểm tra trùng (loại trừ bản ghi hiện tại) trước khi lưu.
        /// Throws <see cref="InvalidOperationException"/> nếu dữ liệu trùng.
        /// </summary>
        public Task<bool> Update(Guid id, T entity) => UpdateWithDuplicateValidation(id, entity);

        /// <summary>Xóa bản ghi theo id.</summary>
        public Task<bool> Delete(Guid id) => _baseDL.Delete(id);

        /// <summary>
        /// Lọc theo text và phân trang. Virtual — subclass có thể override để thêm logic.
        /// </summary>
        public virtual Task<PagedResult<T>> GetPaged(string? searchText, Dictionary<string, string>? columnFilters, int page, int pageSize)
            => _baseDL.GetPaged(searchText, columnFilters, page, pageSize);

        /// <summary>
        /// Xóa đồng thời nhiều bản ghi theo danh sách ID.
        /// Ủy quyền trực tiếp xuống DL; dùng chung cho mọi entity.
        /// </summary>
        public Task<int> BulkDelete(List<Guid> ids) => _baseDL.BulkDelete(ids);

        /// <summary>
        /// Gán audit fields (CreatedDate, CreatedBy, ModifiedDate, ModifiedBy) vào entity.
        /// Chỉ hoạt động khi entity kế thừa <see cref="BaseEntity"/>.
        /// </summary>
        /// <param name="entity">Entity cần gán audit fields.</param>
        /// <param name="isUpdate">
        ///   true  = chỉ cập nhật ModifiedDate/ModifiedBy;<br/>
        ///   false = tạo mới, gán cả CreatedDate/CreatedBy.
        /// </param>
        /// <param name="author">Tên người thực hiện. TODO: lấy từ IHttpContextAccessor.</param>
        protected static void SetAuditFields(BaseEntity entity, bool isUpdate, string author = "System")
        {
            var now = DateTime.Now;
            if (isUpdate)
            {
                entity.ModifiedDate = now;
                entity.ModifiedBy = author;
            }
            else
            {
                entity.CreatedDate = now;
                entity.CreatedBy = author;
                entity.ModifiedDate = now;
                entity.ModifiedBy = author;
            }
        }

        private async Task<Guid> CreateWithDuplicateValidation(T entity)
        {
            if (await _baseDL.HasDuplicate(entity))
                throw new InvalidOperationException(Resource1.Error_Duplicate);
            return await _baseDL.Create(entity);
        }

        private async Task<bool> UpdateWithDuplicateValidation(Guid id, T entity)
        {
            if (await _baseDL.HasDuplicate(entity, id))
                throw new InvalidOperationException(Resource1.Error_Duplicate);
            return await _baseDL.Update(id, entity);
        }
    }
}
