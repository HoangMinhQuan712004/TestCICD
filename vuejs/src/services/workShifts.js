import { http } from './http'

/** Lấy toàn bộ ca làm việc (không phân trang). Dùng cho dropdown/select. */
export function listWorkShifts() {
  return http('/api/WorkShifts')
}

/**
 * Lấy danh sách ca làm việc có phân trang, tìm kiếm và lọc cột.
 * @param {object} opts
 * @param {string}  [opts.searchText]     - Tìm theo mã ca hoặc tên ca.
 * @param {object}  [opts.columnFilters]  - Map cột → giá trị lọc (e.g. { Status: '1' }).
 * @param {number}  [opts.page=1]         - Số trang (bắt đầu từ 1).
 * @param {number}  [opts.pageSize=20]    - Số dòng mỗi trang.
 * @returns {Promise<{data: object[], totalCount: number}>}
 */
export function listWorkShiftsPaged({ searchText, columnFilters, page = 1, pageSize = 20 } = {}) {
  const params = new URLSearchParams()
  if (searchText) params.set('searchText', searchText)
  params.set('page', String(page))
  params.set('pageSize', String(pageSize))

  if (columnFilters && typeof columnFilters === 'object') {
    Object.entries(columnFilters).forEach(([key, value]) => {
      const v = String(value ?? '').trim()
      if (!v) return
      params.set(`columnFilters[${key}]`, v)
    })
  }

  return http(`/api/WorkShifts/paged?${params.toString()}`)
}

/** Lấy chi tiết 1 ca làm việc theo ID. */
export function getWorkShift(id) {
  return http(`/api/WorkShifts/${id}`)
}

/** Tạo mới ca làm việc. Trả về object chứa workShiftId vừa tạo. */
export function createWorkShift(payload) {
  return http('/api/WorkShifts', {
    method: 'POST',
    body: JSON.stringify(payload),
  })
}

/** Cập nhật ca làm việc theo ID. */
export function updateWorkShift(id, payload) {
  return http(`/api/WorkShifts/${id}`, {
    method: 'PUT',
    body: JSON.stringify(payload),
  })
}

/** Xóa 1 ca làm việc theo ID. */
export function deleteWorkShift(id) {
  return http(`/api/WorkShifts/${id}`, { method: 'DELETE' })
}

/** Xóa đồng thời nhiều ca làm việc. */
export function bulkDeleteWorkShifts(ids) {
  return http('/api/WorkShifts/bulk-delete', {
    method: 'POST',
    body: JSON.stringify(ids),
  })
}

/**
 * Cập nhật trạng thái cho nhiều ca cùng lúc.
 * @param {string[]} ids    - Danh sách GUID.
 * @param {0|1}      status - 1 = Đang áp dụng, 0 = Ngừng áp dụng.
 */
export function bulkStatusWorkShifts(ids, status) {
  return http('/api/WorkShifts/bulk-status', {
    method: 'POST',
    body: JSON.stringify({ ids, status }),
  })
}
