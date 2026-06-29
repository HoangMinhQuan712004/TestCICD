namespace MISA.Web06.Common.Attribute
{
    /// <summary>
    /// Đánh dấu property sẽ được tìm kiếm (LIKE) khi gọi GetPaged.
    /// Dùng trên các property kiểu string trong entity.
    /// Ví dụ: [Searchable] public string EmployeeName { get; set; }
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class SearchableAttribute : System.Attribute
    {
    }
}
