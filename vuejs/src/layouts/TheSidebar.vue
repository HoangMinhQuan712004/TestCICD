<template>
  <aside class="sidebar" :class="{ 'collapsed': isCollapsed }">
    <!-- Menu items -->
    <nav class="sidebar-menu">
      <template v-for="item in menuItems" :key="item.id">
        <!-- Separator -->
        <div v-if="item.type === 'separator'" class="menu-separator"></div>

        <!-- Regular item -->
        <BaseTooltip v-else :content="activeFlyout?.id === item.id ? '' : item.title" placement="right">
          <div
            class="menu-item"
            :class="{
              'active': activeSection === item.id || isFlyoutGroupActive(item),
              'has-children': item.children && !item.flyout,
              'has-flyout': item.flyout,
              'open': openMenus[item.id]
            }"
            @click="handleClick(item)"
            @mouseenter="item.flyout ? openFlyout(item, $event) : null"
            @mouseleave="item.flyout ? schedulCloseFlyout() : null"
          >
            <i :class="item.icon" class="menu-icon"></i>
            <span class="menu-label">{{ item.title }}</span>
            <span v-if="item.isNew" class="badge-new">New</span>
            <i
              v-if="item.children && !item.flyout"
              class="fas menu-chevron"
              :class="openMenus[item.id] ? 'fa-chevron-up' : 'fa-chevron-down'"
            ></i>
            <i v-if="item.flyout" class="fas fa-chevron-right menu-chevron"></i>
          </div>
        </BaseTooltip>

        <!-- Sub-menu (non-flyout) -->
        <div
          v-if="item.children && !item.flyout && openMenus[item.id]"
          class="submenu"
        >
          <BaseTooltip
            v-for="child in item.children"
            :key="child.id"
            :content="child.title"
            placement="right"
          >
            <div
              class="submenu-item"
              :class="{ 'active': activeSection === child.id }"
              @click.stop="selectMenu(child.id, child.route)"
            >
              {{ child.title }}
            </div>
          </BaseTooltip>
        </div>
      </template>
    </nav>

    <!-- Flyout mega menu -->
    <Teleport to="body">
      <div
        v-if="activeFlyout"
        class="flyout-panel"
        :style="{ top: flyoutY + 'px', left: flyoutX + 'px' }"
        @mouseenter="cancelCloseFlyout"
        @mouseleave="schedulCloseFlyout"
      >
        <div class="flyout-groups">
          <div v-for="group in activeFlyout.groups" :key="group.title" class="flyout-group">
            <div class="flyout-group-title">{{ group.title }}</div>
            <div
              v-for="child in group.items"
              :key="child.id"
              class="flyout-item"
              :class="{ 'active': activeSection === child.id }"
              @click="selectFlyoutItem(child)"
            >
              <i v-if="activeSection === child.id" class="fas fa-level-down-alt flyout-item-icon"></i>
              {{ child.title }}
            </div>
          </div>
        </div>
      </div>
    </Teleport>

    <!-- Footer collapse -->
    <BaseTooltip :content="isCollapsed ? 'Phóng to' : 'Thu gọn'" placement="right">
      <div class="sidebar-footer" @click="toggleSidebar">
      <i class="fas fa-sidebar-icon" :class="isCollapsed ? 'fa-indent' : 'fa-outdent'"></i>
      <span v-if="!isCollapsed">Thu gọn</span>
    </div>
    </BaseTooltip>
  </aside>
</template>

<script setup>
import { ref, reactive } from 'vue'
import { useRouter } from 'vue-router'
import BaseTooltip from '@/components/base/BaseTooltip.vue'

const router = useRouter()
const isCollapsed = ref(false)
const activeSection = ref('ca-lam-viec')
const openMenus = reactive({})

// Flyout state
const activeFlyout = ref(null)
const flyoutY = ref(0)
const flyoutX = ref(0)
let closeTimer = null

const menuItems = [
  { id: 'tong-quan',     title: 'Tổng quan',              icon: 'qtsx-icon icon-tong-quan',  route: '/tong-quan' },
  { id: 'don-dat-hang',  title: 'Đơn đặt hàng',           icon: 'qtsx-icon icon-don-hang',   route: '/don-dat-hang' },
  { id: 'ke-hoach',      title: 'Kế hoạch sản xuất',      icon: 'qtsx-icon icon-ke-hoach',   children: [
    { id: 'ke-hoach-1',  title: 'Lệnh sản xuất',          route: '/ke-hoach/lenh-san-xuat' },
    { id: 'ke-hoach-2',  title: 'Kế hoạch NVL',           route: '/ke-hoach/ke-hoach-nvl' },
  ]},
  { id: 'dieu-phoi',     title: 'Điều phối và thực thi',  icon: 'qtsx-icon icon-dieu-phoi',  children: [
    { id: 'dieu-phoi-1', title: 'Phân công công việc',    route: '/dieu-phoi/phan-cong' },
  ]},
  { id: 'kiem-tra',      title: 'Kiểm tra chất lượng',    icon: 'qtsx-icon icon-kiem-tra',   children: [
    { id: 'kiem-tra-1',  title: 'Phiếu kiểm tra',         route: '/kiem-tra/phieu-kiem-tra' },
  ]},
  { id: 'kho-vat-tu',    title: 'Kho vật tư',             icon: 'qtsx-icon icon-kho',        children: [
    { id: 'kho-1',       title: 'Xuất nhập kho',          route: '/kho/xuat-nhap' },
    { id: 'kho-2',       title: 'Tồn kho',                route: '/kho/ton-kho' },
  ]},
  { id: 'gia-thanh',     title: 'Giá thành kế hoạch',     icon: 'qtsx-icon icon-gia-thanh',  children: [
    { id: 'gia-thanh-1', title: 'GT định mức sản phẩm',      route: '/gia-thanh/gt-dinh-muc' },
    { id: 'gia-thanh-2', title: 'GTKH theo đơn đặt hàng',    route: '/gia-thanh/gtkh-don-hang' },
  ]},
  { id: 'thue-gia-cong', title: 'Thuê gia công',          icon: 'qtsx-icon icon-thue',       children: [
    { id: 'thue-1',      title: 'Đơn thuê gia công',      route: '/thue-gia-cong/don-thue' },
  ]},
  { type: 'separator' },
  { id: 'bao-cao',       title: 'Báo cáo',                icon: 'qtsx-icon icon-bao-cao',    route: '/bao-cao' },
  { type: 'separator' },
  { id: 'san-pham',      title: 'Sản phẩm, NVL',          icon: 'qtsx-icon icon-san-pham',   children: [
    { id: 'san-pham-1',  title: 'Vật tư hàng hóa',            route: '/san-pham/vat-tu-hang-hoa' },
    { id: 'san-pham-2',  title: 'Nhóm vật tư hàng hóa',       route: '/san-pham/nhom-vat-tu' },
    { id: 'san-pham-3',  title: 'Định mức nguyên vật liệu',    route: '/san-pham/dinh-muc-nvl' },
    { id: 'san-pham-4',  title: 'Nguyên vật liệu thay thế',    route: '/san-pham/nvl-thay-the' },
  ]},
  { id: 'quy-trinh',     title: 'Quy trình sản xuất',     icon: 'qtsx-icon icon-quy-trinh',  children: [
    { id: 'quy-trinh-1', title: 'Công đoạn',               route: '/quy-trinh/cong-doan' },
    { id: 'quy-trinh-2', title: 'Quy trình sản xuất',      route: '/quy-trinh/quy-trinh' },
  ]},
  { id: 'nang-luc',      title: 'Năng lực sản xuất',      icon: 'qtsx-icon icon-nang-luc',   children: [
    { id: 'nang-luc-1',  title: 'Tổ sản xuất',             route: '/nang-luc/to-san-xuat' },
    { id: 'nang-luc-2',  title: 'Máy móc',                 route: '/nang-luc/may-moc' },
    { id: 'nang-luc-3',  title: 'Nhóm năng lực',           route: '/nang-luc/nhom-nang-luc' },
  ]},
  {
    id: 'danh-muc-khac',
    title: 'Danh mục khác',
    icon: 'qtsx-icon icon-danh-muc',
    flyout: true,
    groups: [
      {
        title: 'Đối tượng',
        items: [
          { id: 'khach-hang',  title: 'Khách hàng',                  route: '/khach-hang' },
          { id: 'nha-cung-cap',title: 'Nhà cung cấp',                route: '/nha-cung-cap' },
          { id: 'nhan-vien',   title: 'Nhân viên',                   route: '/nhan-vien' },
          { id: 'doi-tuong',   title: 'Đối tượng tập hợp chi phí',   route: '/doi-tuong' },
        ]
      },
      {
        title: 'Lịch làm việc',
        items: [
          { id: 'ca-lam-viec',   title: 'Ca làm việc',   route: '/work-shifts' },
          { id: 'ngay-nghi',     title: 'Ngày nghỉ',     route: '/ngay-nghi' },
          { id: 'lich-lam-viec', title: 'Lịch làm việc', route: '/lich-lam-viec' },
        ]
      },
      {
        title: 'Khác',
        items: [
          { id: 'co-cau-to-chuc', title: 'Cơ cấu tổ chức',        route: '/co-cau-to-chuc' },
          { id: 'kho-dmk',        title: 'Kho',                    route: '/kho' },
          { id: 'don-vi-tinh',    title: 'Đơn vị tính',            route: '/don-vi-tinh' },
          { id: 'ly-do-dung',     title: 'Lý do dừng công việc',   route: '/ly-do-dung' },
          { id: 'loai-tien',      title: 'Loại tiền',              route: '/loai-tien' },
        ]
      }
    ]
  },
  {
    id: 'thiet-lap',
    title: 'Thiết lập',
    icon: 'qtsx-icon icon-thiet-lap',
    flyout: true,
    estimatedHeight: 180,
    groups: [
      {
        title: 'Thiết lập',
        items: [
          { id: 'thong-tin-cty',    title: 'Thông tin công ty',     route: '/thiet-lap/thong-tin-cty' },
          { id: 'nguoi-dung',       title: 'Người dùng, vai trò',   route: '/thiet-lap/nguoi-dung' },
          { id: 'tuy-chon',         title: 'Tùy chọn',              route: '/thiet-lap/tuy-chon' },
          { id: 'ket-noi-ung-dung', title: 'Kết nối ứng dụng',      route: '/thiet-lap/ket-noi' },
        ]
      },
      {
        title: 'Tiện ích',
        items: [
          { id: 'nhac-nho',    title: 'Nhắc nhở thông minh', route: '/thiet-lap/nhac-nho' },
          { id: 'nhat-ky',     title: 'Nhật ký truy cập',    route: '/thiet-lap/nhat-ky' },
        ]
      }
    ]
  },
]

// Kiểm tra menu cha có item con đang active không (dùng cho flyout)
const isFlyoutGroupActive = (item) => {
  if (!item.flyout || !item.groups) return false
  return item.groups.some(g => g.items.some(i => i.id === activeSection.value))
}

const openFlyout = (item, event) => {
  cancelCloseFlyout()
  activeFlyout.value = item
  const rect = event.currentTarget.getBoundingClientRect()
  const estimatedHeight = item.estimatedHeight ?? 280
  const maxY = window.innerHeight - estimatedHeight - 16
  flyoutY.value = Math.min(rect.top, maxY)
  flyoutX.value = isCollapsed.value ? 52 : 220
}

const schedulCloseFlyout = () => {
  closeTimer = setTimeout(() => { activeFlyout.value = null }, 150)
}

const cancelCloseFlyout = () => {
  clearTimeout(closeTimer)
}

const selectFlyoutItem = (child) => {
  activeFlyout.value = null
  selectMenu(child.id, child.route)
}

const toggleSidebar = () => {
  isCollapsed.value = !isCollapsed.value
  emit('toggle', isCollapsed.value)
}

const handleClick = (item) => {
  if (item.flyout) return // flyout dùng hover, không click
  if (item.children) {
    openMenus[item.id] = !openMenus[item.id]
    if (openMenus[item.id]) activeSection.value = item.id
  } else {
    selectMenu(item.id, item.route)
  }
}

const selectMenu = (id, route) => {
  activeSection.value = id
  if (route && route !== '#') router.push(route)
}

const emit = defineEmits(['toggle'])
</script>

<style scoped>
.sidebar {
  width: 220px;
  height: calc(100vh - var(--header-height));
  background: #111827;
  color: #9ca3af;
  display: flex;
  flex-direction: column;
  position: fixed;
  left: 0;
  top: var(--header-height);
  z-index: 1000;
  transition: width 0.3s cubic-bezier(0.4, 0, 0.2, 1);
  overflow: hidden;
  white-space: nowrap;
}

.sidebar-menu {
  flex: 1;
  overflow-y: auto;
  overflow-x: hidden;
  padding: 8px 0;
  scrollbar-width: thin;
  scrollbar-color: rgba(255,255,255,0.1) transparent;
}

.sidebar-menu::-webkit-scrollbar { width: 4px; }
.sidebar-menu::-webkit-scrollbar-thumb { background: rgba(255,255,255,0.1); border-radius: 2px; }

/* Separator */
.menu-separator {
  height: 1px;
  background: rgba(255,255,255,0.06);
  margin: 8px 16px;
}

/* Menu item */
.menu-item {
  display: flex;
  align-items: center;
  gap: 10px;
  padding: 12px 16px;
  cursor: pointer;
  font-size: 13px;
  font-weight: 400;
  color: #9ca3af;
  transition: background 0.15s, color 0.15s;
  user-select: none;
  position: relative;
}

.menu-item:hover {
  background: rgba(255,255,255,0.07);
  color: #fff;
}

.menu-item.active {
  background: #00b594;
  color: #fff;
  font-weight: 600;
}

.menu-item.active .menu-icon { color: #fff; }

.menu-icon {
  width: 18px;
  text-align: center;
  font-size: 14px;
  flex-shrink: 0;
  color: #9ca3af;
  transition: color 0.15s;
}

.menu-label {
  flex: 1;
  max-width: 140px;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}

.menu-chevron {
  font-size: 10px;
  color: #9ca3af;
  transition: transform 0.2s;
  flex-shrink: 0;
}

/* Submenu */
.submenu {
  background: rgba(0,0,0,0.15);
}

.submenu-item {
  padding: 8px 16px 8px 44px;
  font-size: 13px;
  color: #a0aab8;
  cursor: pointer;
  transition: background 0.15s, color 0.15s;
  white-space: nowrap;
}

.submenu-item:hover {
  background: rgba(255,255,255,0.05);
  color: #fff;
}

.submenu-item.active {
  color: #00e5bb;
  font-weight: 600;
}

/* Badge */
.badge-new {
  font-size: 10px;
  font-weight: 700;
  padding: 1px 6px;
  background: #ef4444;
  color: #fff;
  border-radius: 10px;
  margin-left: auto;
  flex-shrink: 0;
}

/* Footer */
.sidebar-footer {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 10px;
  padding: 14px 18px;
  font-size: 13px;
  color: #9ca3af;
  border-top: 1px solid rgba(255,255,255,0.06);
  cursor: pointer;
  transition: color 0.15s, background 0.15s;
}

.sidebar-footer:hover {
  background: rgba(255,255,255,0.05);
  color: #fff;
}

.sidebar-footer i { font-size: 16px; }

/* Flyout mega menu */
.flyout-panel {
  position: fixed;
  background: #1a2535;
  border: 1px solid rgba(255,255,255,0.08);
  border-radius: 8px;
  padding: 20px 24px;
  z-index: 2000;
  box-shadow: 6px 6px 24px rgba(0,0,0,0.4);
  min-width: 480px;
}

.flyout-groups {
  display: flex;
  gap: 40px;
}

.flyout-group {
  display: flex;
  flex-direction: column;
  min-width: 140px;
}

.flyout-group-title {
  font-size: 11px;
  font-weight: 600;
  color: #6b7a99;
  text-transform: uppercase;
  letter-spacing: 0.06em;
  margin-bottom: 10px;
  padding-bottom: 8px;
  border-bottom: 1px solid rgba(255,255,255,0.06);
}

.flyout-item {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 7px 10px;
  font-size: 13px;
  color: #9ca3af;
  cursor: pointer;
  border-radius: 5px;
  transition: background 0.15s, color 0.15s;
  white-space: nowrap;
}

.flyout-item:hover {
  background: rgba(255,255,255,0.07);
  color: #fff;
}

.flyout-item.active {
  background: rgba(0, 181, 148, 0.15);
  color: #00e5bb;
  font-weight: 600;
}

.flyout-item-icon {
  font-size: 11px;
  color: #00e5bb;
  flex-shrink: 0;
}

/* BaseTooltip wrapper cần full width trong sidebar */
.sidebar-menu :deep(.bt-wrap),
.submenu :deep(.bt-wrap),
.sidebar-footer :deep(.bt-wrap) {
  display: block;
  max-width: 100%;
}

/* Collapsed */
.sidebar.collapsed {
  width: 52px;
}

.sidebar.collapsed .menu-label,
.sidebar.collapsed .menu-chevron,
.sidebar.collapsed .badge-new,
.sidebar.collapsed .sidebar-footer span,
.sidebar.collapsed .menu-separator,
.sidebar.collapsed .submenu {
  display: none;
}

.sidebar.collapsed .menu-item {
  justify-content: center;
  padding: 12px 0;
}

.sidebar.collapsed .menu-icon {
  width: 20px;
  height: 20px;
  font-size: 16px;
  flex-shrink: 0;
  margin: 0;
  display: flex;
  align-items: center;
  justify-content: center;
}

.sidebar.collapsed .sidebar-footer {
  justify-content: center;
  padding: 14px 0;
}
</style>
