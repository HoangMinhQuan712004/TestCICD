using MISA.Web06.Common.Base;
using MISA.Web06.Common.Attribute;
using System.ComponentModel.DataAnnotations;

namespace Misa.Web.API.Model
{
    /// <summary>
    /// Model Customer dùng chung cho API/BL/DL.
    /// DataAnnotations được dùng để validate input từ request body.
    /// </summary>
    [Configtable("Customers")]
    public class Customer : BaseEntity
    {
        /// <summary>
        /// Khóa chính khách hàng (GUID).
        /// </summary>
        public Guid CustomerId { get; set; }

        /// <summary>
        /// Mã khách hàng, bắt buộc, tối đa 20 ký tự, không được trùng.
        /// </summary>
        [Searchable]
        [CheckDuplicate]
        [Required]
        [StringLength(20)]
        public string CustomerCode { get; set; } = string.Empty;

        /// <summary>
        /// Tên khách hàng, bắt buộc, tối đa 100 ký tự.
        /// </summary>
        [Searchable]
        [Required]
        [StringLength(100)]
        public string CustomerName { get; set; } = string.Empty;

        /// <summary>
        /// Loại khách hàng: 0 = Cá nhân, 1 = Doanh nghiệp.
        /// </summary>
        [Range(0, 1)]
        public int CustomerType { get; set; }

        /// <summary>
        /// Email khách hàng, phải đúng định dạng nếu có nhập.
        /// </summary>
        [Searchable]
        [EmailAddress]
        [StringLength(255)]
        public string? Email { get; set; }

        /// <summary>
        /// Số điện thoại, tối đa 20 ký tự.
        /// </summary>
        [StringLength(20)]
        public string? PhoneNumber { get; set; }

        /// <summary>
        /// Địa chỉ khách hàng, tối đa 255 ký tự.
        /// </summary>
        [StringLength(255)]
        public string? Address { get; set; }

        /// <summary>
        /// Người tạo bản ghi.
        /// </summary>
        public string? CreatedBy { get; set; }

        /// <summary>
        /// Thời gian tạo bản ghi.
        /// </summary>
        public DateTime? CreatedDate { get; set; }

        /// <summary>
        /// Người sửa gần nhất.
        /// </summary>
        public int? ModifiedBy { get; set; }

        /// <summary>
        /// Thời gian sửa gần nhất.
        /// </summary>
        public DateTime? ModifiedDate { get; set; }
    }
}
