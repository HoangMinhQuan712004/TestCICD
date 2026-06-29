import { http } from './http'

export function listEmployees() {
  return http('/api/Employees')
}

export function listEmployeesPaged({ searchText, columnFilters, page = 1, pageSize = 100 } = {}) {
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

  return http(`/api/Employees/paged?${params.toString()}`)
}

export function getEmployee(id) {
  return http(`/api/Employees/${id}`)
}

export function createEmployee(payload) {
  return http('/api/Employees', {
    method: 'POST',
    body: JSON.stringify(payload),
  })
}

export function updateEmployee(id, payload) {
  return http(`/api/Employees/${id}`, {
    method: 'PUT',
    body: JSON.stringify(payload),
  })
}

export function deleteEmployee(id) {
  return http(`/api/Employees/${id}`, { method: 'DELETE' })
}

