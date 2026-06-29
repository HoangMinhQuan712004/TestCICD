import { defineStore } from 'pinia'
import {
  createWorkShift,
  deleteWorkShift,
  listWorkShiftsPaged,
  updateWorkShift,
  bulkDeleteWorkShifts,
  bulkStatusWorkShifts,
} from '@/services/workShifts'
import { toWorkShiftStatusBool, WorkShiftStatus } from '@/constants/workShiftStatus'

export const useWorkShiftStore = defineStore('workShift', {
  state: () => ({
    workShifts: [],  // Danh sách ca làm việc hiện tại (đã qua _fromApi)
    total: 0,         // Tổng số bản ghi (dùng cho phân trang server-side)
    loading: false,
    error: null,
  }),

  actions: {
    /** Bật/tắt loading flag; tự reset error khi bắt đầu load. */
    _setLoading(val) {
      this.loading = val
      if (val) this.error = null
    },

    /**
     * Format chuỗi thời gian từ backend "HH:mm:ss" xuống "HH:mm" để hiển thị trên UI.
     * Backend trả về TimeSpan string dạng "HH:mm:ss"; ta chỉ cần 5 ký tự đầu.
     */
    _formatTime(t) {
      if (!t) return ''
      return String(t).substring(0, 5)
    },

    /**
     * Parse "HH:mm" (từ time picker) thành "HH:mm:00" để gửi lên backend.
     * Backend C# dùng TimeOnly nên cần đủ 3 phần HH:mm:ss.
     */
    _toTimeSpan(t) {
      if (!t) return null
      return t.length === 5 ? `${t}:00` : t
    },

    /**
     * Map bản ghi từ API response sang dạng store/UI dùng.
     * Chuẩn hóa key names (camelCase) và format các trường thời gian.
     */
    _fromApi(s) {
      return {
        id: s?.workShiftId,
        shiftCode: s?.shiftCode,
        shiftName: s?.shiftName,
        startTime: this._formatTime(s?.startTime),
        endTime: this._formatTime(s?.endTime),
        breakStartTime: this._formatTime(s?.breakStartTime),
        breakEndTime: this._formatTime(s?.breakEndTime),
        workingHours: s?.workingHours,
        breakHours: s?.breakHours,
        description: s?.description,
        // API trả về bool (sau khi DB chuyển sang boolean) — đề phòng các bản ghi cũ trả về int
        status: toWorkShiftStatusBool(s?.status ?? WorkShiftStatus.ACTIVE),
        createdDate: s?.createdDate,
        createdBy: s?.createdBy,      // dùng cho cột "Người tạo" trong bảng
        modifiedDate: s?.modifiedDate,
        modifiedBy: s?.modifiedBy,    // dùng cho cột "Người sửa" trong bảng
      }
    },

    /**
     * Map từ dạng store sang API payload.
     * Các trường audit (createdDate/modifiedDate) được backend ghi đè;
     * giá trị gửi lên chỉ là placeholder để tránh null validation lỗi.
     */
    _toPayload(s) {
      const now = new Date().toISOString()
      return {
        workShiftId: s?.id || '00000000-0000-0000-0000-000000000000',
        shiftCode: s?.shiftCode?.trim() || '',
        shiftName: s?.shiftName?.trim() || '',
        startTime: this._toTimeSpan(s?.startTime),
        endTime: this._toTimeSpan(s?.endTime),
        breakStartTime: this._toTimeSpan(s?.breakStartTime) || null,
        breakEndTime: this._toTimeSpan(s?.breakEndTime) || null,
        workingHours: s?.workingHours ?? null,
        breakHours: s?.breakHours ?? null,
        description: s?.description || null,
        status: toWorkShiftStatusBool(s?.status ?? WorkShiftStatus.ACTIVE),
        createdDate: now,
        modifiedDate: now,
      }
    },

    /**
     * Tải danh sách ca làm việc từ server (phân trang, tìm kiếm, lọc cột).
     * Re-throw lỗi để WorkShiftList.vue có thể show toast phù hợp.
     */
    async fetchWorkShifts({ searchText, columnFilters, page = 1, pageSize = 20 } = {}) {
      this._setLoading(true)
      try {
        const paged = await listWorkShiftsPaged({ searchText, columnFilters, page, pageSize })
        // Hỗ trợ cả PascalCase và camelCase trong response (phòng khi backend thay đổi serialization)
        const items = paged?.data || paged?.Data || []
        this.total = paged?.totalCount || paged?.TotalCount || items.length
        this.workShifts = items.map(this._fromApi.bind(this))
      } catch (err) {
        this.error = err?.message || String(err)
        this.workShifts = []
        // Re-throw để UI (WorkShiftList) có thể bắt và hiện toast lỗi
        throw err
      } finally {
        this._setLoading(false)
      }
    },

    /**
     * Lưu ca làm việc: tự động chọn create hay update dựa vào sự tồn tại của id.
     * Dùng làm entry point chung cho WorkShiftList.handleSave.
     */
    async saveWorkShift(workShift) {
      if (workShift?.id) return await this.updateWorkShift(workShift)
      return await this.createWorkShift(workShift)
    },

    /**
     * Tạo ca làm việc mới và thêm vào đầu danh sách (optimistic update).
     * Nếu backend trả về ID mới thì dùng; fallback về ID đã gửi lên.
     */
    async createWorkShift(workShift) {
      this._setLoading(true)
      try {
        const payload = this._toPayload(workShift)
        const result = await createWorkShift(payload)
        const id = result?.workShiftId || payload.workShiftId
        this.workShifts.unshift({ ...workShift, id })
        this.total++
        return id
      } finally {
        this._setLoading(false)
      }
    },

    /** Cập nhật ca làm việc, sync lại dòng trong store và trả về id. */
    async updateWorkShift(workShift) {
      this._setLoading(true)
      try {
        const payload = this._toPayload(workShift)
        await updateWorkShift(workShift.id, payload)
        const index = this.workShifts.findIndex(s => s.id === workShift.id)
        if (index !== -1) this.workShifts[index] = { ...this.workShifts[index], ...workShift }
        return workShift.id
      } finally {
        this._setLoading(false)
      }
    },

    /** Xóa 1 ca làm việc và lọc ra khỏi danh sách store; giảm total. */
    async removeWorkShift(id) {
      this._setLoading(true)
      try {
        await deleteWorkShift(id)
        this.workShifts = this.workShifts.filter(s => s.id !== id)
        this.total--
      } finally {
        this._setLoading(false)
      }
    },

    /** Xóa nhiều ca làm việc và lọc chúng ra khỏi danh sách store. */
    async bulkRemove(ids) {
      this._setLoading(true)
      try {
        await bulkDeleteWorkShifts(ids)
        this.workShifts = this.workShifts.filter(s => !ids.includes(s.id))
        this.total -= ids.length
      } finally {
        this._setLoading(false)
      }
    },

    /** Cập nhật trạng thái nhiều ca và sync lại trong store (optimistic update). */
    async bulkUpdateStatus(ids, status) {
      this._setLoading(true)
      try {
        await bulkStatusWorkShifts(ids, status)
        this.workShifts = this.workShifts.map(s =>
          ids.includes(s.id) ? { ...s, status } : s
        )
      } finally {
        this._setLoading(false)
      }
    },
  },
})
