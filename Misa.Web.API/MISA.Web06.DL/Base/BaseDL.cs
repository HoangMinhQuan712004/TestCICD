using Dapper;
using Microsoft.Extensions.Configuration;
using MISA.Web06.Common.Attribute;
using MISA.Web06.Common.Helpers;
using MISA.Web06.Common.Model;
using MISA.Web06.DL.Helpers;
using MISA.Web06.DL.Interface;
using Npgsql;
using System.Reflection;

namespace MISA.Web06.DL.Base
{
    /// <summary>
    /// Base implementation cho Data Layer.
    /// Cung cap CRUD generic theo convention:
    /// - Ten bang: {TypeName}s (vd: Employee -> Employees)
    /// - Khoa chinh: {TypeName}Id (vd: EmployeeId)
    /// </summary>
    public class BaseDL<T> : IBaseDL<T> where T : class
    {
        private readonly string _connectionString;

        public BaseDL(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Missing ConnectionStrings:DefaultConnection.");
        }

        /// <summary>
        /// Lay danh sach du lieu.
        /// </summary>
        public async Task<IEnumerable<T>> GetAll()
        {
            var tableName = GetTableName();
            var sql = $"SELECT * FROM {tableName};";

            await using var cnn = new NpgsqlConnection(_connectionString);
            return await cnn.QueryAsync<T>(sql);
        }

        /// <summary>
        /// Lay 1 ban ghi theo id.
        /// </summary>
        public async Task<T?> GetById(Guid id)
        {
            var tableName = GetTableName();
            var keyColumn = GetKeyPropertyName();
            var sql = $"SELECT * FROM {tableName} WHERE {keyColumn} = @id;";

            await using var cnn = new NpgsqlConnection(_connectionString);
            return await cnn.QueryFirstOrDefaultAsync<T>(sql, new { id });
        }

        /// <summary>
        /// Tao moi 1 ban ghi va tra ve id vua tao.
        /// </summary>
        public async Task<Guid> Create(T entity)
        {
            var tableName = GetTableName();
            var keyProperty = GetKeyProperty();

            if (keyProperty.PropertyType == typeof(Guid) && (Guid)keyProperty.GetValue(entity)! == Guid.Empty)
            {
                keyProperty.SetValue(entity, Guid.NewGuid());
            }

            var insertProperties = GetWritablePropertiesIncludingKey();
            var columns = string.Join(", ", insertProperties.Select(p => ToSnakeCase(p.Name)));
            var values = string.Join(", ", insertProperties.Select(p => $"@{p.Name}"));
            var sql = $"INSERT INTO {tableName} ({columns}) VALUES ({values});";

            await using var cnn = new NpgsqlConnection(_connectionString);
            await cnn.ExecuteAsync(sql, entity);
            return (Guid)keyProperty.GetValue(entity)!;
        }

        /// <summary>
        /// Cap nhat ban ghi theo id.
        /// </summary>
        public async Task<bool> Update(Guid id, T entity)
        {
            var tableName = GetTableName();
            var keyProperty = GetKeyProperty();
            var keyColumn = GetKeyPropertyName(); // Lấy tên cột đã được bọc dấu ngoặc kép

            if (keyProperty.PropertyType == typeof(Guid))
            {
                keyProperty.SetValue(entity, id);
            }

            var writeProperties = GetWritablePropertiesExcludingKey();
            var setClause = string.Join(", ", writeProperties.Select(p => $"{ToSnakeCase(p.Name)} = @{p.Name}"));
            var sql = $"UPDATE {tableName} SET {setClause} WHERE {keyColumn} = @id;";

            await using var cnn = new NpgsqlConnection(_connectionString);
            var affected = await cnn.ExecuteAsync(sql, new DynamicParameters(entity).AddDynamicParamsWithId(id));
            return affected > 0;
        }

        /// <summary>
        /// Xoa ban ghi theo id.
        /// </summary>
        public async Task<bool> Delete(Guid id)
        {
            var tableName = GetTableName();
            var keyColumn = GetKeyPropertyName();
            var sql = $"DELETE FROM {tableName} WHERE {keyColumn} = @id;";

            await using var cnn = new NpgsqlConnection(_connectionString);
            var affected = await cnn.ExecuteAsync(sql, new { id });
            return affected > 0;
        }

        /// <summary>
        /// Kiem tra du lieu trung theo cac property duoc danh dau [CheckDuplicate].
        /// Co the bo qua 1 id khi update.
        /// </summary>
        public async Task<bool> HasDuplicate(T entity, Guid? excludeId = null)
        {
            var duplicateProperties = typeof(T).GetProperties()
                .Where(p => p.GetCustomAttribute<CheckDuplicateAttribute>() != null)
                .ToList();

            if (duplicateProperties.Count == 0)
            {
                return false;
            }

            var tableName = GetTableName();
            var keyColumn = GetKeyPropertyName();
            var conditions = new List<string>(); // chứa chuỗi SQL:
            var parameters = new DynamicParameters();// chứa giá trị: 

            foreach (var property in duplicateProperties)
            {
                var value = property.GetValue(entity);
                if (value is null)
                {
                    continue;
                }

                var paramName = $"@{property.Name}";
                conditions.Add($"{ToSnakeCase(property.Name)} = {paramName}");
                parameters.Add(property.Name, value);
            }

            if (conditions.Count == 0)
            {
                return false;
            }

            var where = string.Join(" OR ", conditions);
            var sql = $"SELECT COUNT(1) FROM {tableName} WHERE ({where})";

            if (excludeId.HasValue)
            {
                sql += $" AND {keyColumn} <> @ExcludeId";
                parameters.Add("ExcludeId", excludeId.Value);
            }

            sql += ";";

            await using var cnn = new NpgsqlConnection(_connectionString);
            var count = await cnn.ExecuteScalarAsync<int>(sql, parameters);
            return count > 0;
        }

        /// <summary>
        /// Lọc và phân trang — 1 round-trip DB duy nhất.
        /// Cột tìm kiếm được lấy từ cache [Searchable], kết hợp với column filters.
        /// </summary>
        public async Task<PagedResult<T>> GetPaged(string? searchText, Dictionary<string, string>? columnFilters, int page, int pageSize)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;

            var tableName = GetTableName();
            var cols = SearchColumnCache.Get<T>();
            // Chỉ cho phép filter theo đúng property của entity để tránh:
            // - key lạ (vd: searchText/page/pageSize) bị ghép vào WHERE gây lỗi "Unknown column"
            // - rủi ro SQL injection qua tên cột
            var allowedProps = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Select(p => p.Name)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            Dictionary<string, string>? safeFilters = null;
            if (columnFilters != null && columnFilters.Count > 0)
            {
                safeFilters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (var (key, value) in columnFilters)
                {
                    if (string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(value)) continue;
                    if (!allowedProps.Contains(key)) continue;

                    // Chuẩn hóa key về đúng casing của property (để khớp tên cột nếu DB theo property name)
                    var normalizedKey = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                        .First(p => string.Equals(p.Name, key, StringComparison.OrdinalIgnoreCase))
                        .Name;

                    safeFilters[normalizedKey] = value;
                }

                if (safeFilters.Count == 0) safeFilters = null;
            }

            // OR mode khi có cả searchText lẫn columnFilters:
            // cho phép tìm theo tên/mã CA hoặc theo trạng thái trong cùng 1 query
            bool orMode = !string.IsNullOrWhiteSpace(searchText) && safeFilters != null && safeFilters.Count > 0;
            var (whereClause, parameters) = SqlQueryBuilder.BuildSearchAndFilter(searchText, cols, safeFilters, orMode);

            parameters.Add("offset", (page - 1) * pageSize);
            parameters.Add("pageSize", pageSize);

            var batchSql = SqlQueryBuilder.BuildPagedBatch(tableName, whereClause);

            await using var cnn = new NpgsqlConnection(_connectionString);
            using var multi = await cnn.QueryMultipleAsync(batchSql, parameters);

            var totalCount = await multi.ReadFirstAsync<int>();
            var data = await multi.ReadAsync<T>();

            return new PagedResult<T>
            {
                Data = data,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        /// <summary>Xóa hàng loạt bản ghi.</summary>
        public async Task<int> BulkDelete(List<Guid> ids)
        {
            if (ids == null || ids.Count == 0) return 0;
            var tableName = GetTableName();
            var keyColumn = GetKeyPropertyName();
            var sql = $"DELETE FROM {tableName} WHERE {keyColumn} = ANY(@ids);";

            await using var cnn = new NpgsqlConnection(_connectionString);
            return await cnn.ExecuteAsync(sql, new { ids = ids.ToArray() });
        }

        /// <summary>Cập nhật trạng thái hàng loạt (mặc định cột Status — kiểu bool).</summary>
        public async Task<int> BulkUpdateStatus(List<Guid> ids, bool status)
        {
            if (ids == null || ids.Count == 0) return 0;
            var tableName = GetTableName();
            var keyColumn = GetKeyPropertyName();
            var sql = $"UPDATE {tableName} SET status = @status WHERE {keyColumn} = ANY(@ids);";

            await using var cnn = new NpgsqlConnection(_connectionString);
            return await cnn.ExecuteAsync(sql, new { ids = ids.ToArray(), status });
        }

        /// <summary>
        /// Lấy tên bảng DB của entity <typeparamref name="T"/>.
        /// Ưu tiên đọc từ <see cref="ConfigtableAttribute"/> nếu có,
        /// ngược lại dùng convention: tên class + "s" (vd: WorkShift → WorkShifts).
        /// Kết quả được bọc trong dấu ngoặc kép để hỗ trợ tên bảng có chữ hoa (PostgreSQL).
        /// </summary>
        private static string GetTableName()
        {
            var attr = typeof(T).GetCustomAttribute<ConfigtableAttribute>();
            var name = attr?.TableName ?? $"{typeof(T).Name}s";
            return $"\"{name}\"";
        }

        /// <summary>
        /// Tìm property khóa chính của entity theo convention: tên class + "Id"
        /// (vd: class WorkShift → property WorkShiftId).
        /// Ném <see cref="InvalidOperationException"/> nếu không tìm thấy — phát hiện sớm khi cấu hình sai.
        /// </summary>
        private static PropertyInfo GetKeyProperty()
        {
            var keyName = $"{typeof(T).Name}Id";
            return typeof(T).GetProperty(keyName)
                ?? throw new InvalidOperationException($"Cannot find key property '{keyName}' on {typeof(T).Name}.");
        }

        /// <summary>
        /// Trả về tên cột khóa chính đã chuyển sang snake_case để dùng trong câu SQL
        /// (vd: WorkShiftId → work_shift_id).
        /// </summary>
        private static string GetKeyPropertyName() => ToSnakeCase(GetKeyProperty().Name);

        /// <summary>
        /// Lấy tất cả property có thể đọc và ghi của entity, loại trừ khóa chính.
        /// Dùng khi build câu UPDATE — không cho phép cập nhật khóa chính.
        /// </summary>
        private static IEnumerable<PropertyInfo> GetWritablePropertiesExcludingKey()
        {
            var keyName = GetKeyProperty().Name;
            return typeof(T).GetProperties()
                .Where(p => p.CanRead && p.CanWrite && !string.Equals(p.Name, keyName, StringComparison.Ordinal));
        }

        /// <summary>
        /// Lấy tất cả property có thể đọc và ghi của entity, bao gồm cả khóa chính.
        /// Dùng khi build câu INSERT — cần ghi đủ toàn bộ cột.
        /// </summary>
        private static IEnumerable<PropertyInfo> GetWritablePropertiesIncludingKey()
        {
            return typeof(T).GetProperties()
                .Where(p => p.CanRead && p.CanWrite);
        }

        /// <summary>
        /// Chuyển tên property từ PascalCase sang snake_case để khớp với tên cột PostgreSQL.
        /// Ví dụ: ShiftCode → shift_code, WorkingHours → working_hours.
        /// Quy tắc: chèn dấu '_' trước mỗi chữ hoa không đứng đầu chuỗi và không đứng sau chữ hoa khác.
        /// </summary>
        private static string ToSnakeCase(string name)
        {
            if (string.IsNullOrEmpty(name)) return name;
            var sb = new System.Text.StringBuilder();
            for (var i = 0; i < name.Length; i++)
            {
                if (i > 0 && char.IsUpper(name[i]) && !char.IsUpper(name[i - 1]))
                    sb.Append('_');
                sb.Append(char.ToLowerInvariant(name[i]));
            }
            return sb.ToString();
        }
    }

    /// <summary>
    /// Extension method cho <see cref="DynamicParameters"/> của Dapper.
    /// </summary>
    internal static class DynamicParametersExtensions
    {
        /// <summary>
        /// Thêm parameter "@id" vào <see cref="DynamicParameters"/> rồi trả về chính nó (fluent).
        /// Dùng trong câu UPDATE để truyền đồng thời cả entity lẫn id vào Dapper
        /// mà không cần tạo anonymous object riêng.
        /// </summary>
        public static DynamicParameters AddDynamicParamsWithId(this DynamicParameters parameters, Guid id)
        {
            parameters.Add("id", id);
            return parameters;
        }
    }
}
