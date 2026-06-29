import { ref, computed } from 'vue'
import { useI18n } from '@/locales/index.js'

/**
 * Quản lý dialog xác nhận xóa cho cả 2 trường hợp: xóa lẻ và xóa nhiều.
 * Trả về state + handlers để mount vào <MDialog>.
 *
 * @param {Object} opts
 * @param {Function} opts.onConfirm - async(id|ids, isBulk) khi user xác nhận
 * @param {string} [opts.singleMsgKey] - i18n key của message xóa lẻ
 * @param {string} [opts.bulkMsgKey] - i18n key của message xóa nhiều (có {count})
 */
export function useConfirmDelete({ onConfirm, singleMsgKey, bulkMsgKey }) {
  const { t } = useI18n()

  const visible    = ref(false)
  const isBulk     = ref(false)
  const targetId   = ref(null)
  const bulkIds    = ref([])

  const message = computed(() => {
    if (isBulk.value) return t(bulkMsgKey, { count: bulkIds.value.length })
    return t(singleMsgKey)
  })

  const confirmSingle = (id) => {
    targetId.value = id
    isBulk.value   = false
    visible.value  = true
  }

  const confirmBulk = (ids) => {
    bulkIds.value = [...ids]
    isBulk.value  = true
    visible.value = true
  }

  const handleConfirm = async () => {
    try {
      if (isBulk.value) await onConfirm(bulkIds.value, true)
      else              await onConfirm(targetId.value, false)
    } finally {
      visible.value = false
    }
  }

  return { visible, isBulk, message, confirmSingle, confirmBulk, handleConfirm }
}
