using System.ComponentModel.DataAnnotations;

namespace MISA.Web06.Common.Base
{
    /// <summary>
    /// Lớp cơ sở cho tất cả entity.
    /// Chứa audit fields chung: người tạo/sửa và thời điểm tạo/sửa.
    /// Mọi entity kế thừa từ đây tự động có đầy đủ các trường này trong DB.
    /// </summary>
    public class BaseEntity
    {
        /// <summary>Ngày tạo bản ghi.</summary>
        public DateTime CreatedDate { get; set; }

        /// <summary>Người tạo bản ghi.</summary>
        [StringLength(100)]
        public string? CreatedBy { get; set; }

        /// <summary>Ngày sửa gần nhất.</summary>
        public DateTime ModifiedDate { get; set; }

        /// <summary>Người sửa gần nhất.</summary>
        [StringLength(100)]
        public string? ModifiedBy { get; set; }
    }
}
