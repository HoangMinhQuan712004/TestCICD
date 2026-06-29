import { ref, watch, onBeforeUnmount } from 'vue'

/**
 * Tạo ref có debounce: khi ref thay đổi, callback chỉ chạy sau khoảng delay.
 * Dùng cho ô tìm kiếm: gõ liên tục không gọi API mỗi lần.
 *
 * @param {*} initial - giá trị khởi tạo
 * @param {Function} cb - callback chạy sau debounce
 * @param {number} delay - ms (mặc định 350)
 * @returns {import('vue').Ref}
 */
export function useDebouncedRef(initial, cb, delay = 350) {
  const value = ref(initial)
  let timer = null

  watch(value, () => {
    clearTimeout(timer)
    timer = setTimeout(() => cb(value.value), delay)
  })

  onBeforeUnmount(() => clearTimeout(timer))

  return value
}
