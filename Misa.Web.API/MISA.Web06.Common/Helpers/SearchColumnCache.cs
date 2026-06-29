using MISA.Web06.Common.Attribute;
using System.Collections.Concurrent;
using System.Reflection;

namespace MISA.Web06.Common.Helpers
{
    /// <summary>
    /// Cache kết quả reflection [Searchable] theo Type.
    /// Reflection chỉ chạy 1 lần duy nhất cho mỗi entity type trong suốt vòng đời app.
    /// </summary>
    public static class SearchColumnCache
    {
        private static readonly ConcurrentDictionary<Type, string[]> _cache = new();

        /// <summary>
        /// Lấy danh sách tên cột có [Searchable] của entity T.
        /// Kết quả được cache lại sau lần đầu tiên.
        /// </summary>
        public static string[] Get<T>() =>
            _cache.GetOrAdd(typeof(T), static t =>
                t.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                 .Where(p => p.GetCustomAttribute<SearchableAttribute>() != null)
                 .Select(p => p.Name)
                 .ToArray());
    }
}
