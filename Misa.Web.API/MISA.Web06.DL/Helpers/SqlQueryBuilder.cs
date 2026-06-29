using Dapper;

namespace MISA.Web06.DL.Helpers
{
    /// <summary>
    /// Helper tách riêng logic build SQL WHERE và paging.
    /// Tái sử dụng được ở bất kỳ Repository/DL nào.
    /// </summary>
    public static class SqlQueryBuilder
    {
        /// <summary>
        /// Build mệnh đề WHERE kết hợp tìm kiếm chung (ILIKE) và lọc cụ thể.
        /// orMode=false (mặc định): (text OR text) AND filter1 AND filter2
        /// orMode=true: text OR text OR filter1 — dùng khi muốn tìm theo tên CA hoặc trạng thái cùng lúc.
        /// Trả về (string.Empty, params rỗng) nếu không có text hoặc filter.
        /// </summary>
        public static (string Where, DynamicParameters Params) BuildSearchAndFilter(
            string? searchText, string[] searchColumns, Dictionary<string, string>? columnFilters,
            bool orMode = false)
        {
            var parameters = new DynamicParameters();
            var conditions = new List<string>();

            // 1. Dựng điều kiện tìm kiếm text chung
            if (!string.IsNullOrWhiteSpace(searchText) && searchColumns.Length > 0)
            {
                var searchConditions = searchColumns.Select((col, i) =>
                {
                    var paramName = $"s{i}";
                    parameters.Add(paramName, $"%{searchText}%");
                    return $"{ToSnakeCase(col)} ILIKE @{paramName}";
                }).ToList();

                if (orMode)
                    // OR mode: thêm từng điều kiện riêng lẻ để join chung với filter bằng OR
                    conditions.AddRange(searchConditions);
                else
                    // AND mode: nhóm text conditions trong ngoặc
                    conditions.Add($"({string.Join(" OR ", searchConditions)})");
            }

            // 2. Dựng điều kiện cho các cột lọc cụ thể
            if (columnFilters != null && columnFilters.Count > 0)
            {
                var filterIndex = 0;
                foreach (var filter in columnFilters)
                {
                    if (string.IsNullOrWhiteSpace(filter.Value)) continue;

                    var paramName = $"f{filterIndex++}";
                    var filterKey = filter.Key?.Trim() ?? string.Empty;
                    if (filterKey.Length == 0) continue;

                    // Status và Id dùng = (exact match), còn lại dùng ILIKE
                    if (filterKey.Equals("Status", StringComparison.OrdinalIgnoreCase) || filterKey.EndsWith("Id", StringComparison.OrdinalIgnoreCase))
                    {
                        conditions.Add($"{ToSnakeCase(filterKey)} = @{paramName}");
                        if (bool.TryParse(filter.Value, out var boolVal))
                            parameters.Add(paramName, boolVal);
                        else if (int.TryParse(filter.Value, out var intVal))
                            parameters.Add(paramName, intVal);
                        else
                            parameters.Add(paramName, filter.Value);
                    }
                    else
                    {
                        conditions.Add($"{ToSnakeCase(filterKey)} ILIKE @{paramName}");
                        parameters.Add(paramName, $"%{filter.Value.Trim()}%");
                    }
                }
            }

            var joiner = orMode ? " OR " : " AND ";
            var where = conditions.Count > 0
                ? $"WHERE {string.Join(joiner, conditions)}"
                : string.Empty;

            return (where, parameters);
        }

        /// <summary>
        /// Build batch SQL gồm COUNT và SELECT trong 1 chuỗi.
        /// Dùng cho QueryMultiple — 1 round-trip duy nhất.
        /// </summary>
        public static string BuildPagedBatch(
            string tableName, string whereClause, string orderBy = "")
        {
            var order = string.IsNullOrWhiteSpace(orderBy) ? string.Empty : $"ORDER BY {orderBy}";
            return $"""
                SELECT COUNT(1) FROM {tableName} {whereClause};
                SELECT * FROM {tableName} {whereClause} {order} LIMIT @pageSize OFFSET @offset;
                """;
        }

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
}
