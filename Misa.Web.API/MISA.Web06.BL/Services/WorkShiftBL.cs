using Misa.Web.API.Model;
using MISA.Web06.BL.Base;
using MISA.Web06.BL.Interface;
using MISA.Web06.DL.Interface;

namespace MISA.Web06.BL.Services
{
    /// <summary>
    /// Business Logic cho Ca làm việc (WorkShift).
    /// Kế thừa BaseBL — tái dùng CRUD, BulkDelete, duplicate validation và SetAuditFields.
    /// Override Create/Update để tính giờ làm việc trước khi lưu.
    /// </summary>
    public class WorkShiftBL : BaseBL<WorkShift>, IWorkShiftBL
    {
        public WorkShiftBL(IBaseDL<WorkShift> baseDL) : base(baseDL) { }

        /// <summary>
        /// Tạo mới ca làm việc. Gán audit fields → gọi base.Create (có kiểm tra trùng ShiftCode).
        /// </summary>
        public new async Task<Guid> Create(WorkShift entity)
        {
            // TODO: truyền user đăng nhập thực từ IHttpContextAccessor thay vì hardcode
            SetAuditFields(entity, false, "Chung Phương");
            return await base.Create(entity);
        }

        /// <summary>
        /// Cập nhật ca làm việc. Gán audit fields → gọi base.Update (có kiểm tra trùng ShiftCode).
        /// </summary>
        public new async Task<bool> Update(Guid id, WorkShift entity)
        {
            SetAuditFields(entity, true, "Chung Phương");
            return await base.Update(id, entity);
        }

        /// <summary>
        /// Cập nhật trạng thái đồng thời nhiều ca (true = Đang áp dụng, false = Ngừng áp dụng).
        /// BulkDelete đã được xử lý bởi BaseBL.
        /// </summary>
        public Task<int> BulkUpdateStatus(List<Guid> ids, bool status) => _baseDL.BulkUpdateStatus(ids, status);
    }
}
