using Misa.Web.API.Model;
using MISA.Web06.BL.Base;
using MISA.Web06.Common;
using MISA.Web06.DL.Interface;
using System.Text.RegularExpressions;

namespace MISA.Web06.BL.Services
{
    /// <summary>
    /// Business Logic riêng cho Customer.
    /// Kế thừa BaseBL để tái sử dụng: CheckDuplicate, GetAll, GetById, GetPaged, Create, Update, Delete.
    /// Chỉ thêm validate đặc thù nghiệp vụ của Customer tại đây.
    /// </summary>
    public class BLCustomer : BaseBL<Customer>
    {
        public BLCustomer(IBaseDL<Customer> baseDL) : base(baseDL)
        {
        }

        /// <summary>
        /// Validate nghiệp vụ trước khi lưu Customer.
        /// Gọi hàm này thủ công từ Create/Update override nếu cần.
        /// </summary>
        public async Task BeforeSave(Customer entity, bool isCreate)
        {
            // 1. Validate số điện thoại nếu có nhập
            if (!string.IsNullOrWhiteSpace(entity.PhoneNumber) && !IsValidPhoneNumber(entity.PhoneNumber))
            {
                throw new InvalidOperationException(Resource1.Validation_InvalidPhone);
            }

            // 2. Validate Email nếu có nhập (tầng bổ sung bên cạnh [EmailAddress] attribute)
            if (!string.IsNullOrWhiteSpace(entity.Email) && !IsValidEmail(entity.Email))
            {
                throw new InvalidOperationException(Resource1.Validation_InvalidEmailSimple);
            }

            await Task.CompletedTask;
        }

        /// <summary>
        /// Kiểm tra định dạng email bằng Regex.
        /// </summary>
        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// Kiểm tra định dạng số điện thoại: cho phép dấu +, khoảng trắng, dấu gạch ngang.
        /// Sau khi chuẩn hóa phải có 9-11 chữ số.
        /// </summary>
        private bool IsValidPhoneNumber(string phone)
        {
            var normalized = phone.Replace(" ", "").Replace("-", "").Replace(".", "");
            return Regex.IsMatch(normalized, @"^\+?\d{9,11}$");
        }
    }
}
