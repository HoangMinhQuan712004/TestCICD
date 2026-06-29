import vi from './vi.js'

const locales = { vi }
let currentLocale = 'vi'

export function setLocale(locale) {
  if (locales[locale]) currentLocale = locale
}

export function t(key, params = {}) {
  const parts = key.split('.')
  let v = locales[currentLocale]
  for (const p of parts) {
    if (v == null || typeof v !== 'object') return key
    v = v[p]
  }
  if (typeof v !== 'string') return key
  return v.replace(/\{(\w+)\}/g, (_, k) => (params[k] != null ? String(params[k]) : `{${k}}`))
}

export function useI18n() {
  return { t }
}
