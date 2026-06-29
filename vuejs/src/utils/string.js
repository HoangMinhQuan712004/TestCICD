/**
 * Ký tự Latin không decompose qua NFD nhưng có base ASCII tương đương.
 * Thêm vào đây khi cần hỗ trợ thêm ngôn ngữ/ký tự.
 */
const LATIN_OVERRIDES = {
  đ: 'd', Đ: 'D', // Tiếng Việt
  ł: 'l', Ł: 'L', // Tiếng Ba Lan
  ø: 'o', Ø: 'O', // Tiếng Na Uy / Đan Mạch
}

/**
 * Chuẩn hóa chuỗi: bỏ dấu thanh + dấu phụ, map ký tự đặc biệt về ASCII, lowercase.
 * Dùng cho tìm kiếm không phân biệt dấu.
 *
 * Ví dụ: 'Ngừng Sử Dụng' → 'ngung su dung'
 *        'đang'           → 'dang'
 *        'ngư'            → 'ngu'
 */
export const removeAccents = (str) =>
  str
    .normalize('NFD')
    .replace(/[̀-ͯ]/g, '')        // bỏ combining diacritical marks (tone + dấu phụ)
    .replace(/[^\x00-\x7F]/g, c => LATIN_OVERRIDES[c] ?? c)  // map non-ASCII còn sót
    .toLowerCase()
