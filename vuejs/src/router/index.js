import { createRouter, createWebHistory } from 'vue-router'
import DefaultLayout from '../layouts/DefaultLayout.vue'

// ===== Eager load (trang thường xuyên dùng) =====
import CandidateList from '../views/candidate/CandidateList.vue'
import WorkShiftList from '../views/workshift/WorkShiftList.vue'

// ===== Lazy load helper — dùng BasePage với props =====
// Khi tạo trang mới, chỉ cần thay thế component này
// bằng import động tới view thực, không cần sửa router.
const makePlaceholder = (title, icon = 'fas fa-layer-group') => ({
  name: title,
  render() {
    return null // Sẽ được mount qua BasePage bên dưới
  }
})

// ===== Route factory — tạo route nhanh từ path + title + icon =====
const placeholder = (path, name, title, icon = 'fas fa-layer-group') => ({
  path,
  name,
  component: () => import('../views/base/BasePage.vue'),
  props: { title, icon }
})

const routes = [
  {
    path: '/',
    component: DefaultLayout,
    children: [
      {
        path: '',
        redirect: '/work-shifts'
      },
      {
        path: 'work-shifts',
        name: 'WorkShiftList',
        component: WorkShiftList
      },

      // ===== Tổng quan =====
      placeholder('tong-quan', 'TongQuan', 'Tổng quan', 'qtsx-icon icon-tong-quan'),

      // ===== Đơn đặt hàng =====
      placeholder('don-dat-hang', 'DonDatHang', 'Đơn đặt hàng', 'qtsx-icon icon-don-hang'),

      // ===== Kế hoạch sản xuất =====
      placeholder('ke-hoach/lenh-san-xuat', 'LenhSanXuat', 'Lệnh sản xuất', 'qtsx-icon icon-ke-hoach'),
      placeholder('ke-hoach/ke-hoach-nvl', 'KeHoachNVL', 'Kế hoạch NVL', 'qtsx-icon icon-ke-hoach'),

      // ===== Điều phối và thực thi =====
      placeholder('dieu-phoi/phan-cong', 'PhanCong', 'Phân công công việc', 'qtsx-icon icon-dieu-phoi'),

      // ===== Kiểm tra chất lượng =====
      placeholder('kiem-tra/phieu-kiem-tra', 'PhieuKiemTra','Phiếu kiểm tra', 'qtsx-icon icon-kiem-tra'),
      placeholder('kho/xuat-nhap', 'XuatNhapKho', 'Xuất nhập kho', 'qtsx-icon icon-kho'),
      placeholder('kho/ton-kho', 'TonKho', 'Tồn kho', 'qtsx-icon icon-kho'),
      // ===== Kho vật tư =====
      // {
      //   path: 'kho/xuat-nhap',
      //   name: 'XuatNhapKho',
      //   component: () => import('../views/DI/InventoryItem/InventoryItemList.vue')
      // },
      // {
      //   path: 'kho/ton-kho',
      //   name: 'TonKho',
      //   component: () => import('../views/DI/InventoryItem/InventoryItemList.vue')
      // },

      // ===== Giao việc =====
      //placeholder('giao-viec', 'GiaoViec', 'Giao việc', 'qtsx-icon icon-giao-viec'),

      // ===== Giá thành =====
      placeholder('gia-thanh/gt-dinh-muc',  'GTDinhMuc',   'GT định mức sản phẩm',    'qtsx-icon icon-gia-thanh'),
      placeholder('gia-thanh/gtkh-don-hang', 'GTKHDonHang', 'GTKH theo đơn đặt hàng', 'qtsx-icon icon-gia-thanh'),

      // ===== Thuê gia công =====
      placeholder('thue-gia-cong', 'ThueGiaCong', 'Thuê gia công', 'qtsx-icon icon-thue'),

      // ===== Truy xuất nguồn gốc =====
      //placeholder('truy-xuat', 'TruyXuat', 'Truy xuất nguồn gốc', 'qtsx-icon icon-truy-xuat'),

      // ===== Báo cáo =====
      placeholder('bao-cao', 'BaoCao', 'Báo cáo', 'qtsx-icon icon-bao-cao'),

      // ===== Danh mục =====
      placeholder('san-pham/vat-tu-hang-hoa', 'VatTuHangHoa',  'Vật tư hàng hóa',          'qtsx-icon icon-san-pham'),
      placeholder('san-pham/nhom-vat-tu',     'NhomVatTu',     'Nhóm vật tư hàng hóa',     'qtsx-icon icon-san-pham'),
      placeholder('san-pham/dinh-muc-nvl',    'DinhMucNVL',    'Định mức nguyên vật liệu',  'qtsx-icon icon-san-pham'),
      placeholder('san-pham/nvl-thay-the',    'NVLThayThe',    'Nguyên vật liệu thay thế',  'qtsx-icon icon-san-pham'),
      placeholder('quy-trinh/cong-doan',      'CongDoan',      'Công đoạn',                 'qtsx-icon icon-quy-trinh'),
      placeholder('quy-trinh/quy-trinh',      'QuyTrinhSX',    'Quy trình sản xuất',        'qtsx-icon icon-quy-trinh'),
      placeholder('nang-luc/to-san-xuat',     'ToSanXuat',     'Tổ sản xuất',               'qtsx-icon icon-nang-luc'),
      placeholder('nang-luc/may-moc',         'MayMoc',        'Máy móc',                   'qtsx-icon icon-nang-luc'),
      placeholder('nang-luc/nhom-nang-luc',   'NhomNangLuc',   'Nhóm năng lực',             'qtsx-icon icon-nang-luc'),
      // ===== Danh mục khác — Đối tượng =====
      placeholder('khach-hang',   'KhachHang',  'Khách hàng',                'fas fa-users'),
      placeholder('nha-cung-cap', 'NhaCungCap', 'Nhà cung cấp',              'fas fa-truck'),
      placeholder('nhan-vien',    'NhanVien',   'Nhân viên',                 'fas fa-user-tie'),
      placeholder('doi-tuong',    'DoiTuong',   'Đối tượng tập hợp chi phí', 'fas fa-layer-group'),

      // ===== Danh mục khác — Lịch làm việc =====
      placeholder('ngay-nghi',     'NgayNghi',    'Ngày nghỉ',     'fas fa-calendar-times'),
      placeholder('lich-lam-viec', 'LichLamViec', 'Lịch làm việc', 'fas fa-calendar-alt'),

      // ===== Danh mục khác — Khác =====
      placeholder('co-cau-to-chuc', 'CoCauToChuc', 'Cơ cấu tổ chức',       'fas fa-sitemap'),
      placeholder('kho',            'KhoDanhMuc',  'Kho',                   'fas fa-warehouse'),
      placeholder('don-vi-tinh',    'DonViTinh',   'Đơn vị tính',           'fas fa-ruler'),
      placeholder('ly-do-dung',     'LyDoDung',    'Lý do dừng công việc',  'fas fa-stop-circle'),
      placeholder('loai-tien',      'LoaiTien',    'Loại tiền',             'fas fa-coins'),

      // ===== Thiết lập =====
      placeholder('thiet-lap/thong-tin-cty', 'ThongTinCty',   'Thông tin công ty',    'qtsx-icon icon-thiet-lap'),
      placeholder('thiet-lap/nguoi-dung',    'NguoiDung',     'Người dùng, vai trò',  'qtsx-icon icon-thiet-lap'),
      placeholder('thiet-lap/tuy-chon',      'TuyChon',       'Tùy chọn',             'qtsx-icon icon-thiet-lap'),
      placeholder('thiet-lap/ket-noi',       'KetNoiUngDung', 'Kết nối ứng dụng',     'qtsx-icon icon-thiet-lap'),
      placeholder('thiet-lap/nhac-nho',      'NhacNho',       'Nhắc nhở thông minh',  'qtsx-icon icon-thiet-lap'),
      placeholder('thiet-lap/nhat-ky',       'NhatKy',        'Nhật ký truy cập',     'qtsx-icon icon-thiet-lap'),
    ]
  }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

export default router
