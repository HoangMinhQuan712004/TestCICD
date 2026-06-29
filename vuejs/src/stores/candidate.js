import { defineStore } from 'pinia'
import { createEmployee, deleteEmployee, listEmployees, listEmployeesPaged, updateEmployee } from '@/services/employees'

export const useCandidateStore = defineStore('candidate', {
  state: () => ({
    candidates: [],
    total: 0,
    loading: false,
    error: null
  }),
  
  actions: {
    _setLoading(val) {
      this.loading = val
      if (val) this.error = null
    },

    _toCandidateFromEmployee(e) {
      const genderText = e?.gender === 1 ? 'Nam' : e?.gender === 0 ? 'Nữ' : ''
      let educations = []
      let experiences = []
      try { educations = e?.educations ? JSON.parse(e.educations) : [] } catch { educations = [] }
      try { experiences = e?.experiences ? JSON.parse(e.experiences) : [] } catch { experiences = [] }

      return {
        id: e?.employeeId,
        employeeCode: e?.employeeCode,
        fullName: e?.employeeName,
        phone: e?.phone,
        email: e?.email,
        birthday: e?.birthday,
        gender: genderText,
        source: e?.source,
        hrInCharge: e?.hrInCharge,
        collaborator: e?.collaborator,
        country: e?.country,
        city: e?.city,
        ward: e?.ward,
        address: e?.address,
        educations,
        applyDate: e?.applyDate,
        latestWorkplace: e?.latestWorkplace,
        experiences,
        status: e?.status || 'Ứng tuyển',
        referrerName: e?.referrerName,
        avatarColor: e?.avatarColor,
        rating: Number.isFinite(Number(e?.rating)) ? Number(e.rating) : 0,
      }
    },

    _toEmployeePayloadFromCandidate(c) {
      const gender = c?.gender === 'Nam' ? 1 : c?.gender === 'Nữ' ? 0 : 2
      const age = this._ageFromBirthday(c?.birthday)
      const now = new Date().toISOString()
      const employeeCode = (c?.employeeCode && String(c.employeeCode).trim()) || `NV-${Date.now()}`

      return {
        employeeId: c?.id,
        employeeCode,
        employeeName: c?.fullName || '',
        gender,
        age,
        email: c?.email || '',
        phone: c?.phone || null,
        birthday: c?.birthday || null,
        source: c?.source || null,
        hrInCharge: c?.hrInCharge || null,
        collaborator: c?.collaborator || null,
        country: c?.country || null,
        city: c?.city || null,
        ward: c?.ward || null,
        address: c?.address || null,
        educations: JSON.stringify(c?.educations || []),
        applyDate: c?.applyDate || null,
        latestWorkplace: c?.latestWorkplace || null,
        experiences: JSON.stringify(c?.experiences || []),
        status: c?.status || 'Ứng tuyển',
        referrerName: c?.referrerName || null,
        avatarColor: c?.avatarColor || null,
        rating: Number.isFinite(Number(c?.rating)) ? Number(c.rating) : 0,
        createdBy: 'vuejs',
        createdDate: now,
        modifiedBy: 0,
        modifiedDate: now,
      }
    },

    _ageFromBirthday(birthday) {
      if (!birthday) return 18
      const dob = new Date(birthday)
      if (Number.isNaN(dob.getTime())) return 18
      const now = new Date()
      let age = now.getFullYear() - dob.getFullYear()
      const m = now.getMonth() - dob.getMonth()
      if (m < 0 || (m === 0 && now.getDate() < dob.getDate())) age--
      if (age < 18) return 18
      if (age > 65) return 65
      return age
    },

    async fetchCandidates({ searchText, columnFilters, page = 1, pageSize = 100 } = {}) {
      this._setLoading(true)
      try {
        const hasColumnFilters = columnFilters && Object.keys(columnFilters).length > 0
        let employees = []

        if (hasColumnFilters || searchText || page > 0) { // Luôn dùng API phân trang khi có yêu cầu
          const paged = await listEmployeesPaged({ searchText, columnFilters, page, pageSize })
          employees = paged?.data || paged?.Data || []
          this.total = paged?.totalRecord || paged?.TotalRecord || employees.length
        } else {
          employees = await listEmployees()
          this.total = employees.length
        }

        this.candidates = (employees || []).map(this._toCandidateFromEmployee)
      } catch (err) {
        this.error = err?.message || String(err)
        this.candidates = []
      } finally {
        this._setLoading(false)
      }
    },

    async createCandidate(candidate) {
      this._setLoading(true)
      try {
        const payload = this._toEmployeePayloadFromCandidate(candidate)
        const result = await createEmployee(payload)
        // API trả { employeeId }, nên mình set lại id để UI dùng được ngay
        const id = result?.employeeId || payload.employeeId
        this.candidates.unshift({ ...candidate, id })
        return id
      } finally {
        this._setLoading(false)
      }
    },

    async saveCandidate(candidate) {
      if (candidate?.id) {
        return await this.updateCandidate(candidate)
      }
      return await this.createCandidate(candidate)
    },

    async updateCandidate(candidate) {
      this._setLoading(true)
      try {
        const payload = this._toEmployeePayloadFromCandidate(candidate)
        await updateEmployee(candidate.id, payload)
        const index = this.candidates.findIndex(c => c.id === candidate.id)
        if (index !== -1) this.candidates[index] = { ...this.candidates[index], ...candidate }
      } finally {
        this._setLoading(false)
      }
    },

    async removeCandidate(id) {
      this._setLoading(true)
      try {
        await deleteEmployee(id)
        this.candidates = this.candidates.filter(c => c.id !== id)
      } finally {
        this._setLoading(false)
      }
    },
  }
})
