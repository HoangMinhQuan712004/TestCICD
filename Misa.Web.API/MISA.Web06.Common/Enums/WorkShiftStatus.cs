namespace MISA.Web06.Common.Enums
{
    /// <summary>
    /// Trạng thái Ca làm việc.
    /// Lưu vào DB dưới dạng boolean (true = Active, false = Inactive)
    /// — dùng enum cho code rõ nghĩa, ToBool/ToEnum để convert hai chiều.
    /// </summary>
    public enum WorkShiftStatus
    {
        Inactive = 0,  // false — Ngừng sử dụng
        Active   = 1   // true  — Đang sử dụng
    }

    /// <summary>
    /// Extension methods convert hai chiều giữa enum và bool (giá trị lưu DB).
    /// </summary>
    public static class WorkShiftStatusExtensions
    {
        /// <summary>Active → true, Inactive → false.</summary>
        public static bool ToBool(this WorkShiftStatus status)
            => status == WorkShiftStatus.Active;

        /// <summary>true → Active, false → Inactive.</summary>
        public static WorkShiftStatus ToEnum(this bool value)
            => value ? WorkShiftStatus.Active : WorkShiftStatus.Inactive;
    }
}
