import { useToastStore } from '@/stores/toast'
import { useI18n } from '@/locales/index.js'
import { fetchAndDownload } from '@/utils/file'
import { API_BASE_URL } from '@/services/http'

/**
 * Composable xuất Excel dùng chung.
 * Mọi màn hình list chỉ cần truyền endpoint + filename là dùng được.
 *
 * @param {Object} opts
 * @param {string} opts.endpoint - đường dẫn (vd: '/api/WorkShifts/export')
 * @param {string} opts.filename - tên file tải về
 * @param {string} [opts.startMsgKey] - i18n key của toast bắt đầu (mặc định: 'common.loading')
 * @param {string} [opts.successMsgKey] - i18n key của toast thành công
 * @param {string} [opts.failMsgKey] - i18n key của toast thất bại
 */
export function useExport({ endpoint, filename, startMsgKey, successMsgKey, failMsgKey }) {
  const toast = useToastStore()
  const { t } = useI18n()

  const exportFile = async (queryParams) => {
    try {
      if (startMsgKey) toast.show(t(startMsgKey), 'info')

      const base = API_BASE_URL ? API_BASE_URL.replace(/\/+$/, '') : ''
      const qs   = queryParams ? `?${new URLSearchParams(queryParams).toString()}` : ''
      await fetchAndDownload(`${base}${endpoint}${qs}`, filename)

      if (successMsgKey) toast.show(t(successMsgKey))
    } catch {
      toast.show(failMsgKey ? t(failMsgKey) : 'Export failed', 'error')
    }
  }

  return { exportFile }
}
