/**
 * Helpers format ngày tháng dùng chung toàn app.
 * Tránh mỗi màn hình viết lại logic định dạng.
 */

/**
 * Format ngày dd/MM/yyyy. Trả về '-' nếu không hợp lệ.
 */
export function formatDate(val, empty = '-') {
  if (!val) return empty
  const d = new Date(val)
  if (isNaN(d.getTime())) return empty
  const dd = String(d.getDate()).padStart(2, '0')
  const mm = String(d.getMonth() + 1).padStart(2, '0')
  const yyyy = d.getFullYear()
  return `${dd}/${mm}/${yyyy}`
}

/**
 * Format ngày giờ dd/MM/yyyy HH:mm. Trả về '-' nếu không hợp lệ.
 */
export function formatDateTime(val, empty = '-') {
  if (!val) return empty
  const d = new Date(val)
  if (isNaN(d.getTime())) return empty
  const dd = String(d.getDate()).padStart(2, '0')
  const mm = String(d.getMonth() + 1).padStart(2, '0')
  const yyyy = d.getFullYear()
  const hh = String(d.getHours()).padStart(2, '0')
  const min = String(d.getMinutes()).padStart(2, '0')
  return `${dd}/${mm}/${yyyy} ${hh}:${min}`
}

/**
 * Trim chuỗi "HH:mm:ss" về "HH:mm". Không đụng tới chuỗi đã ngắn hơn 5.
 */
export function trimTime(val) {
  if (!val) return ''
  return String(val).length > 5 ? String(val).substring(0, 5) : String(val)
}

/**
 * "HH:mm" → tổng số phút từ 00:00. null nếu input rỗng.
 */
export function timeToMinutes(t) {
  if (!t) return null
  const [h, m] = String(t).split(':').map(Number)
  return h * 60 + (m || 0)
}
