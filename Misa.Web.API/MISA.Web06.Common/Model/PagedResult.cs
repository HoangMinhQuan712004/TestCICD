namespace MISA.Web06.Common.Model
{
    /// <summary>
    /// Model kết quả phân trang, dùng chung cho mọi entity.
    /// </summary>
    public class PagedResult<T>
    {
        /// <summary>Dữ liệu trang hiện tại.</summary>
        public IEnumerable<T> Data { get; set; } = Enumerable.Empty<T>();

        /// <summary>Tổng số bản ghi thỏa mãn điều kiện lọc.</summary>
        public int TotalCount { get; set; }

        /// <summary>Trang hiện tại (bắt đầu từ 1).</summary>
        public int Page { get; set; }

        /// <summary>Số bản ghi mỗi trang.</summary>
        public int PageSize { get; set; }

        /// <summary>Tổng số trang.</summary>
        public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalCount / PageSize) : 0;
    }
}
