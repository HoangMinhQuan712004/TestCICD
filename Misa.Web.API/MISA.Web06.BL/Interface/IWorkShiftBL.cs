using Misa.Web.API.Model;

namespace MISA.Web06.BL.Interface
{
    /// <summary>
    /// Interface BL cho WorkShift.
    /// BulkDelete đã được chuyển lên IBaseBL dùng chung.
    /// Interface này chỉ thêm BulkUpdateStatus — nghiệp vụ riêng của entity có Status kiểu bool.
    /// </summary>
    public interface IWorkShiftBL : IBaseBL<WorkShift>
    {
        /// <summary>Cập nhật trạng thái (bool) đồng thời nhiều ca làm việc.</summary>
        Task<int> BulkUpdateStatus(List<Guid> ids, bool status);
    }
}
