/**
 * Enum trạng thái Ca làm việc.
 * Giá trị lưu DB là boolean — true = Active, false = Inactive.
 * Dùng enum này thay vì hardcode true/false để code rõ nghĩa.
 */
export const WorkShiftStatus = Object.freeze({
  INACTIVE: false,
  ACTIVE:   true,
})

/**
 * Convert tiện ích — giữ tương thích với code cũ có thể truyền số 1/0.
 */
export function toWorkShiftStatusBool(val) {
  if (val === true || val === false) return val
  if (val === 1 || val === '1' || val === 'true') return true
  return false
}
