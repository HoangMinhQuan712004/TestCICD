export const required = (v, msg = 'Trường này không được để trống') =>
  v === null || v === undefined || v === '' || (Array.isArray(v) && v.length === 0)
    ? msg
    : ''

export const maxLength = (v, max, msg) =>
  v && v.length > max ? (msg || `Độ dài tối đa là ${max} ký tự`) : ''

export const minLength = (v, min, msg) =>
  v && v.length < min ? (msg || `Độ dài tối thiểu là ${min} ký tự`) : ''

export const email = (v) =>
  v && !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(v) ? 'Email không hợp lệ' : ''

export const phone = (v) =>
  v && !/^(0|\+84)[3-9][0-9]{8}$/.test(v.replace(/\s/g, '')) ? 'Số điện thoại không hợp lệ' : ''

// export const idCard = (v) =>
//   v && !/^[0-9]{9,12}$/.test(v) ? 'Số CMND/CCCD không hợp lệ' : ''

export const dateNotFuture = (v) => {
  if (!v) return ''
  const d = new Date(v)
  if (isNaN(d.getTime())) return 'Ngày không hợp lệ'
  const endOfToday = new Date()
  endOfToday.setHours(23, 59, 59, 999)
  return d > endOfToday ? 'Không được nhập ngày lớn hơn ngày hiện tại' : ''
}

export const dateTimeNotFuture = (v) => {
  if (!v) return ''
  const d = new Date(v)
  if (isNaN(d.getTime())) return 'Ngày giờ không hợp lệ'
  return d > new Date() ? 'Không được nhập ngày giờ lớn hơn thời điểm hiện tại' : ''
}

export const numeric = (v) =>
  v !== '' && v !== null && v !== undefined && isNaN(Number(v)) ? 'Vui lòng nhập số hợp lệ' : ''

export const minVal = (v, min, msg) =>
  v !== '' && v !== null && Number(v) < min ? (msg || `Giá trị tối thiểu là ${min}`) : ''

export const maxVal = (v, max, msg) =>
  v !== '' && v !== null && Number(v) > max ? (msg || `Giá trị tối đa là ${max}`) : ''

/**
 * Chạy tuần tự danh sách rule functions, trả về lỗi đầu tiên tìm thấy.
 * @param {*} value - giá trị cần validate
 * @param {Array<(v: any) => string>} rules - mảng hàm validate; mỗi hàm trả '' nếu hợp lệ
 */
export function runRules(value, rules) {
  for (const rule of rules) {
    const err = rule(value)
    if (err) return err
  }
  return ''
}
