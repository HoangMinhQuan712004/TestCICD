import { ref } from 'vue'

/**
 * Composable quản lý trạng thái sắp xếp đa cột.
 *
 * Cách dùng:
 *   const { sorts, handleHeaderClick, getSortInfo, clearSort, sortData } = useSort()
 *
 * Click lần 1 → ASC, click lần 2 → DESC, click lần 3 → xóa sort.
 * Giữ Shift + click để thêm cột vào multi-sort.
 */
export function useSort(initialSorts = []) {
  /** @type {import('vue').Ref<Array<{field: string, direction: 'asc'|'desc'}>>} */
  const sorts = ref([...initialSorts])

  /**
   * Xử lý click vào header cột để toggle sort.
   * @param {string} field - tên field
   * @param {boolean} isMulti - true nếu đang giữ Shift
   */
  const handleHeaderClick = (field, isMulti = false) => {
    const idx = sorts.value.findIndex((s) => s.field === field)

    if (!isMulti) {
      if (idx === -1) {
        sorts.value = [{ field, direction: 'asc' }]
      } else if (sorts.value[idx].direction === 'asc') {
        sorts.value = [{ field, direction: 'desc' }]
      } else {
        sorts.value = []
      }
    } else {
      if (idx === -1) {
        sorts.value = [...sorts.value, { field, direction: 'asc' }]
      } else if (sorts.value[idx].direction === 'asc') {
        sorts.value = sorts.value.map((s) =>
          s.field === field ? { ...s, direction: 'desc' } : s,
        )
      } else {
        sorts.value = sorts.value.filter((s) => s.field !== field)
      }
    }
  }

  /**
   * Set sort trực tiếp (dùng từ column menu).
   * @param {string} field
   * @param {'asc'|'desc'|null} direction - null = xóa sort cho field này
   */
  const setSort = (field, direction) => {
    if (!direction) {
      sorts.value = sorts.value.filter((s) => s.field !== field)
    } else {
      const idx = sorts.value.findIndex((s) => s.field === field)
      if (idx === -1) {
        // Append vào cuối — giữ nguyên các cột sort trước đó
        sorts.value = [...sorts.value, { field, direction }]
      } else {
        sorts.value = sorts.value.map((s) => (s.field === field ? { ...s, direction } : s))
      }
    }
  }

  /**
   * Xóa sort của 1 cột hoặc tất cả.
   * @param {string|null} field - null = xóa tất cả
   */
  const clearSort = (field = null) => {
    sorts.value = field ? sorts.value.filter((s) => s.field !== field) : []
  }

  /**
   * Lấy thông tin sort của 1 cột.
   * @returns {{ field, direction, priority } | null}
   */
  const getSortInfo = (field) => {
    const idx = sorts.value.findIndex((s) => s.field === field)
    if (idx === -1) return null
    return { ...sorts.value[idx], priority: idx + 1 }
  }

  /**
   * Sắp xếp client-side một mảng dữ liệu theo trạng thái sorts hiện tại.
   * - Hỗ trợ tiếng Việt qua String.localeCompare với locale 'vi'.
   * - null/undefined/'' luôn xếp cuối bất kể hướng sort.
   */
  const sortData = (data) => {
    if (!sorts.value.length) return [...data]

    return [...data].sort((a, b) => {
      for (const sort of sorts.value) {
        const aVal = a[sort.field]
        const bVal = b[sort.field]

        const aEmpty = aVal === null || aVal === undefined || aVal === ''
        const bEmpty = bVal === null || bVal === undefined || bVal === ''

        if (aEmpty && bEmpty) continue
        if (aEmpty) return 1
        if (bEmpty) return -1

        let cmp = 0
        if (typeof aVal === 'number' && typeof bVal === 'number') {
          cmp = aVal - bVal
        } else if (aVal instanceof Date || bVal instanceof Date) {
          cmp = new Date(aVal) - new Date(bVal)
        } else {
          cmp = String(aVal).localeCompare(String(bVal), 'vi', { sensitivity: 'base' })
        }

        if (cmp !== 0) return sort.direction === 'desc' ? -cmp : cmp
      }
      return 0
    })
  }

  return { sorts, handleHeaderClick, setSort, clearSort, getSortInfo, sortData }
}
