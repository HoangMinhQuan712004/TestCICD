/**
 * Helpers tải file dùng chung. Tránh mỗi màn hình tự tạo blob URL + click <a>.
 */

/**
 * Tạo link tải tạm thời từ Blob và tự động click.
 * Revoke URL sau khi click để tránh leak bộ nhớ.
 */
export function downloadBlob(blob, filename) {
  const url = URL.createObjectURL(blob)
  const a   = document.createElement('a')
  a.href = url
  a.download = filename
  document.body.appendChild(a)
  a.click()
  document.body.removeChild(a)
  URL.revokeObjectURL(url)
}

/**
 * Fetch URL và tải kết quả về dưới dạng file.
 * Ném Error nếu response không OK — caller bắt để show toast.
 */
export async function fetchAndDownload(url, filename, options = {}) {
  const res = await fetch(url, options)
  if (!res.ok) throw new Error(`HTTP ${res.status}`)
  const blob = await res.blob()
  downloadBlob(blob, filename)
}
