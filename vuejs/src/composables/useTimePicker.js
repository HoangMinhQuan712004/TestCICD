import { ref, computed, onMounted, onBeforeUnmount } from 'vue'

/**
 * Composable cung cấp logic cho custom time picker dạng dropdown.
 * Dùng chung cho mọi form có trường nhập giờ (WorkShiftForm, LeaveForm, v.v.).
 *
 * @param {import('vue').Ref<object>} formData
 *   Ref tới object formData chứa các trường thời gian (e.g. formData.value.startTime).
 * @param {(field: string, value: string) => void} [onTimeChanged]
 *   Callback được gọi sau mỗi lần một trường thời gian thay đổi.
 *   Dùng để trigger validate hoặc recalculate từ component cha.
 *
 * @example
 * const { timeOptions, activeDropdown, selectTime, handleTimeBlur } = useTimePicker(
 *   formData,
 *   (field) => {
 *     if (field === 'startTime' || field === 'endTime') validateField(field)
 *     recalcHours()
 *   }
 * )
 */
export function useTimePicker(formData, onTimeChanged) {
  /** Key của dropdown đang mở. Chuỗi rỗng = không có dropdown nào mở. */
  const activeDropdown = ref('')

  /**
   * Danh sách các mốc giờ 30 phút: 00:00, 00:30, ..., 23:30 (48 mục).
   * Computed để chỉ tạo 1 lần; dùng chung cho tất cả time picker trong cùng component.
   */
  const timeOptions = computed(() => {
    const options = []
    for (let h = 0; h < 24; h++) {
      const hh = String(h).padStart(2, '0')
      options.push(`${hh}:00`)
      options.push(`${hh}:30`)
    }
    return options
  })

  /** Đóng tất cả dropdown khi click ra ngoài (lắng nghe trên document). */
  const closeDropdown = () => { activeDropdown.value = '' }
  onMounted(() => document.addEventListener('click', closeDropdown))
  onBeforeUnmount(() => document.removeEventListener('click', closeDropdown))

  /**
   * Chọn giờ từ dropdown list.
   * Cập nhật formData[field], đóng dropdown, gọi callback.
   *
   * @param {string} field - Tên trường trong formData (e.g. 'startTime').
   * @param {string} time  - Giá trị "HH:mm" được chọn.
   */
  const selectTime = (field, time) => {
    formData.value[field] = time
    activeDropdown.value = ''
    onTimeChanged?.(field, time)
  }

  /**
   * Normalize chuỗi người dùng nhập tự do thành "HH:mm".
   * Hỗ trợ nhiều dạng input:
   *   "9"    → "09:00"
   *   "930"  → "09:30"
   *   "9:3"  → "09:03"
   *   "25:0" → "23:00" (clamp giờ ≤ 23, phút ≤ 59)
   *
   * @param {string} val - Chuỗi người dùng nhập.
   * @returns {string} Chuỗi "HH:mm" đã chuẩn hóa, hoặc chuỗi rỗng nếu input rỗng.
   */
  const normalizeTimeInput = (val) => {
    if (!val) return ''
    const sanitized = String(val).replace(/[^\d:]/g, '')
    if (!sanitized) return ''

    let h = '00', m = '00'
    if (sanitized.includes(':')) {
      const parts = sanitized.split(':')
      h = parts[0] || '0'
      m = parts[1] || '0'
    } else if (sanitized.length <= 2) {
      h = sanitized
    } else {
      h = sanitized.substring(0, sanitized.length - 2)
      m = sanitized.substring(sanitized.length - 2)
    }

    let hn = parseInt(h, 10)
    let mn = parseInt(m, 10)
    if (isNaN(hn)) hn = 0
    if (isNaN(mn)) mn = 0
    if (hn > 23) hn = 23
    if (mn > 59) mn = 59

    return `${String(hn).padStart(2, '0')}:${String(mn).padStart(2, '0')}`
  }

  /**
   * Xử lý blur event trên ô nhập giờ:
   * normalize chuỗi → cập nhật formData → gọi callback.
   *
   * @param {string} field - Tên trường trong formData.
   */
  const handleTimeBlur = (field) => {
    const val = formData.value[field]
    if (val) formData.value[field] = normalizeTimeInput(val)
    onTimeChanged?.(field, formData.value[field])
  }

  return { timeOptions, activeDropdown, selectTime, normalizeTimeInput, handleTimeBlur, closeDropdown }
}
