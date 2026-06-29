import { ref } from 'vue'

/**
 * Composable phát hiện dirty state của form và hiển thị confirm dialog khi đóng.
 * Dùng chung cho mọi modal form có cảnh báo "dữ liệu đã thay đổi, bạn có chắc muốn đóng?"
 *
 * @param {import('vue').Ref<object>} formData - Ref tới dữ liệu form hiện tại.
 * @param {() => void} onConfirmClose          - Callback thực sự đóng form (e.g. emit update:modelValue=false).
 *
 * @example
 * const { showConfirmClose, snapshotForm, handleClose, confirmClose } = useDirtyForm(
 *   formData,
 *   () => emit('update:modelValue', false)
 * )
 *
 * // Sau khi form được populate (trong watch hoặc onMounted):
 * snapshotForm()
 *
 * // Trong template:
 * // <button @click="handleClose">Hủy</button>
 * // <div v-if="showConfirmClose">...</div>
 */
export function useDirtyForm(formData, onConfirmClose) {
  /** JSON snapshot của formData tại thời điểm form được mở / reset. */
  const initialData = ref(null)

  /** Điều khiển hiển thị confirm dialog "có chắc muốn đóng không?". */
  const showConfirmClose = ref(false)

  /**
   * Lưu snapshot trạng thái hiện tại của formData.
   * Gọi sau khi form được populate (cuối watch mở modal, hoặc sau reset).
   */
  const snapshotForm = () => {
    initialData.value = JSON.stringify(formData.value)
  }

  /**
   * Kiểm tra form có bị thay đổi kể từ lần snapshotForm() gần nhất không.
   * @returns {boolean}
   */
  const isDirty = () => JSON.stringify(formData.value) !== initialData.value

  /**
   * Xử lý click nút Đóng hoặc click overlay:
   * nếu form dirty → hiện confirm dialog; nếu không → đóng thẳng.
   */
  const handleClose = () => {
    if (isDirty()) {
      showConfirmClose.value = true
    } else {
      onConfirmClose()
    }
  }

  /** Người dùng xác nhận đóng dù có thay đổi chưa lưu. */
  const confirmClose = () => {
    showConfirmClose.value = false
    onConfirmClose()
  }

  return { initialData, showConfirmClose, snapshotForm, isDirty, handleClose, confirmClose }
}
