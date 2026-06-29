function joinUrl(baseUrl, path) {
  const b = (baseUrl ?? '').replace(/\/+$/, '')
  const p = (path ?? '').replace(/^\/+/, '')
  return b ? `${b}/${p}` : `/${p}`
}

async function readErrorMessage(res) {
  try {
    const data = await res.json()
    return data?.userMsg || data?.message || JSON.stringify(data)
  } catch {
    try {
      return await res.text()
    } catch {
      return 'Request failed'
    }
  }
}

export const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || ''

export async function http(path, options = {}) {
  const url = joinUrl(API_BASE_URL, path)
  const res = await fetch(url, {
    headers: {
      'Content-Type': 'application/json',
      ...(options.headers || {}),
    },
    ...options,
  })

  if (!res.ok) {
    const msg = await readErrorMessage(res)
    const err = new Error(msg || `HTTP ${res.status}`)
    err.status = res.status
    throw err
  }

  if (res.status === 204) return null
  const contentType = res.headers.get('content-type') || ''
  if (contentType.includes('application/json')) return await res.json()
  return await res.text()
}

