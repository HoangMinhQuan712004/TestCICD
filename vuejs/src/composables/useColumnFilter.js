import { ref, computed } from 'vue'

/**
 * Composable quản lý bộ lọc cột (column filter) cho trang danh sách.
 * Tách biệt hoàn toàn khỏi logic fetch — giao tiếp với component qua callback `onApply`.
 *
 * @param {Array<{key: string, label: string, display?: (v: string) => string}>} fieldDefs
 *   Định nghĩa các cột có thể lọc.
 *   - `key`     : tên cột gửi lên API (e.g. 'ShiftCode')
 *   - `label`   : nhãn hiển thị trên chip (e.g. 'Mã ca')
 *   - `display` : hàm format giá trị cho chip (tuỳ chọn; e.g. '1' → 'Đang sử dụng')
 *
 * @param {() => Promise<void>} onApply
 *   Callback không đối số, được gọi sau khi filterForm đã được cập nhật.
 *   Component chịu trách nhiệm: reset trang, gọi fetchData và dùng buildColumnFilters().
 *
 * @example
 * const { filterForm, activeFilter, activeFilterChips, buildColumnFilters,
 *         toggleColumnFilter, applyColumnFilter, clearFilterField,
 *         removeFilterChip, clearAllFilters } = useColumnFilter(
 *   [
 *     { key: 'ShiftCode', label: 'Mã ca' },
 *     { key: 'Status', label: 'Trạng thái', display: v => v === '1' ? 'Đang sử dụng' : 'Ngừng sử dụng' },
 *   ],
 *   async () => { currentPage.value = 1; await fetchData() }
 * )
 */
export function useColumnFilter(fieldDefs, onApply) {
  const createEmpty = () => Object.fromEntries(fieldDefs.map(f => [f.key, '']))

  /** Bộ lọc đang được áp dụng (dùng để gửi lên API). */
  const filterForm = ref(createEmpty())

  /** Bản nháp trong popup lọc — chưa áp dụng cho đến khi user bấm "Áp dụng". */
  const tempFilterForm = ref(createEmpty())

  /** Key của popup lọc đang mở. null = không có popup nào mở. */
  const activeFilter = ref(null)

  /** Danh sách chip hiển thị trên toolbar ứng với các filter đang hoạt động. */
  const activeFilterChips = computed(() =>
    fieldDefs
      .filter(f => {
        const v = filterForm.value[f.key]
        return v !== '' && v !== null && v !== undefined
      })
      .map(f => ({
        key: f.key,
        label: f.label,
        displayValue: f.display ? f.display(filterForm.value[f.key]) : filterForm.value[f.key],
      }))
  )

  /**
   * Bật/tắt popup lọc theo cột.
   * Khi mở: copy filterForm → tempFilterForm để người dùng chỉnh sửa tạm.
   */
  const toggleColumnFilter = (key) => {
    if (activeFilter.value === key) {
      activeFilter.value = null
    } else {
      tempFilterForm.value = { ...filterForm.value }
      activeFilter.value = key
    }
  }

  /**
   * Áp dụng bộ lọc từ popup: sync tempFilterForm → filterForm, đóng popup, gọi onApply.
   */
  const applyColumnFilter = async () => {
    filterForm.value = { ...tempFilterForm.value }
    activeFilter.value = null
    await onApply()
  }

  /**
   * Xóa 1 trường lọc cụ thể và áp dụng ngay (không cần bấm nút Áp dụng).
   */
  const clearFilterField = async (key) => {
    tempFilterForm.value[key] = ''
    filterForm.value[key] = ''
    activeFilter.value = null
    await onApply()
  }

  /**
   * Xóa chip lọc theo key (click nút × trên chip).
   */
  const removeFilterChip = async (key) => {
    filterForm.value[key] = ''
    tempFilterForm.value[key] = ''
    await onApply()
  }

  /**
   * Xóa toàn bộ bộ lọc và tải lại dữ liệu.
   */
  const clearAllFilters = async () => {
    filterForm.value = createEmpty()
    tempFilterForm.value = createEmpty()
    await onApply()
  }

  /**
   * Build object columnFilters từ filterForm hiện tại.
   * Bỏ qua field rỗng; trả undefined nếu không có filter nào.
   * Dùng trong fetchData và handleGlobalExport.
   */
  const buildColumnFilters = () => {
    const filters = {}
    for (const [k, v] of Object.entries(filterForm.value)) {
      if (v !== '' && v !== null && v !== undefined) filters[k] = v
    }
    return Object.keys(filters).length ? filters : undefined
  }

  return {
    filterForm,
    tempFilterForm,
    activeFilter,
    activeFilterChips,
    toggleColumnFilter,
    applyColumnFilter,
    clearFilterField,
    removeFilterChip,
    clearAllFilters,
    buildColumnFilters,
  }
}
