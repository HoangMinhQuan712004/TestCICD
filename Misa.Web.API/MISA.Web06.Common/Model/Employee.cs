using MISA.Web06.Common.Base;
using MISA.Web06.Common.Attribute;
using System.ComponentModel.DataAnnotations;

namespace Misa.Web.API.Model
{
    /// <summary>
    /// Model Employee dung chung cho API/BL/DL.
    /// DataAnnotations duoc dung de validate input tu request body.
    /// </summary>
    [Configtable("employeea")]
    public class Employee : BaseEntity
    {
        /// <summary>
        /// Khoa chinh nhan vien.
        /// </summary>
        public Guid EmployeeId { get; set; }

        /// <summary>
        /// Ma nhan vien, bat buoc, toi da 20 ky tu.
        /// </summary>
        [Searchable]
        [CheckDuplicate]
        [Required]
        [StringLength(20)]
        public string EmployeeCode { get; set; } = string.Empty;

        /// <summary>
        /// Ten nhan vien, bat buoc, toi da 100 ky tu.
        /// </summary>
        [Searchable]
        [Required]
        [StringLength(100)]
        public string EmployeeName { get; set; } = string.Empty;

        /// <summary>
        /// Gioi tinh theo ma so quy uoc (0-2).
        /// </summary>
        [Range(0, 2)]
        public int Gender { get; set; }

        /// <summary>
        /// Tuoi hop le trong khoang 18-65.
        /// </summary>
        [Range(18, 65)]
        public int Age { get; set; }

        /// <summary>
        /// Email bat buoc va dung dinh dang.
        /// </summary>
        [Searchable]
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [StringLength(20)]
        public string? Phone { get; set; }

        public DateTime? Birthday { get; set; }

        [StringLength(100)]
        public string? Source { get; set; }

        [StringLength(100)]
        public string? HrInCharge { get; set; }

        [StringLength(100)]
        public string? Collaborator { get; set; }

        [StringLength(100)]
        public string? Country { get; set; }

        [StringLength(100)]
        public string? City { get; set; }

        [StringLength(100)]
        public string? Ward { get; set; }

        [StringLength(255)]
        public string? Address { get; set; }

        public string? Educations { get; set; }

        public DateTime? ApplyDate { get; set; }

        [StringLength(255)]
        public string? LatestWorkplace { get; set; }

        public string? Experiences { get; set; }

        [StringLength(100)]
        public string? Status { get; set; }

        [StringLength(100)]
        public string? ReferrerName { get; set; }

        [StringLength(20)]
        public string? AvatarColor { get; set; }

        public int? Rating { get; set; }

        // Audit fields (CreatedDate, CreatedBy, ModifiedDate, ModifiedBy) được kế thừa từ BaseEntity.
        // Lưu ý: ModifiedBy trước đây khai báo sai kiểu int — đã sửa thành string? (khớp DB schema).
    }
}
