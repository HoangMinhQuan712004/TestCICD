<template>
  <header class="header">
    <!-- LEFT: App switcher + Logo + Module + Company -->
    <div class="header-left">
      <div class="nav-item-left">
        <BaseTooltip content="Chuyển ứng dụng">
          <div class="app-switcher">
            <i class="qtsx-icon icon-app-switcher"></i>
          </div>
        </BaseTooltip>
        <BaseTooltip content="Trang chủ">
          <div class="misa-logo"></div>
        </BaseTooltip>
        <span class="module-name">Sản xuất</span>
      </div>

      <!-- Company dropdown -->
      <div class="company-dropdown">
        <span class="company-name">Công ty cổ phần MISA Test - 345</span>
        <i class="qtsx-icon icon-chevron-down company-chevron"></i>
      </div>
    </div>

    <!-- RIGHT: Action icons + Avatar -->
    <div class="header-right">
      <BaseTooltip content="Nhập khẩu / Đồng bộ">
        <div class="hdr-icon">
          <i class="icon-download"></i>
        </div>
      </BaseTooltip>

      <div class="hdr-sep"></div>

      <BaseTooltip content="Kho / Sản phẩm">
        <div class="hdr-icon">
          <i class="qtsx-icon icon-cube"></i>
        </div>
      </BaseTooltip>

      <BaseTooltip content="Thêm người dùng">
        <div class="hdr-icon">
          <i class="qtsx-icon icon-user-plus"></i>
        </div>
      </BaseTooltip>

      <BaseTooltip content="Nhắc việc">
        <div class="hdr-icon">
          <i class="qtsx-icon icon-clock"></i>
        </div>
      </BaseTooltip>

      <BaseTooltip content="Thông báo">
        <div class="hdr-icon">
          <i class="qtsx-icon icon-bell"></i>
        </div>
      </BaseTooltip>

      <BaseTooltip content="Trợ giúp">
        <div class="hdr-icon">
          <i class="qtsx-icon icon-question"></i>
        </div>
      </BaseTooltip>

      <BaseTooltip content="Thêm">
        <div class="hdr-icon">
          <i class="qtsx-icon icon-ellipsis"></i>
        </div>
      </BaseTooltip>

      <BaseTooltip content="Tin tức mới">
        <div class="hdr-icon hdr-icon--orange">
          <i class="qtsx-icon icon-book"></i>
        </div>
      </BaseTooltip>

      <BaseTooltip content="Tài khoản của tôi">
        <div class="hdr-avatar">
          <span>CP</span>
        </div>
      </BaseTooltip>
    </div>
  </header>
</template>

<script setup>
import BaseTooltip from '@/components/base/BaseTooltip.vue'
</script>

<style scoped>
.header {
  height: var(--header-height);
  background: #ffffff;
  border-bottom: 1px solid #e5e7eb;
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 0 16px 0 0;
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  z-index: 1100;
  box-shadow: 0 1px 4px rgba(0, 0, 0, 0.06);
}

/* ===== LEFT ===== */
.header-left {
  display: flex;
  align-items: center;
  height: 100%;
}

.nav-item-left {
  display: flex;
  align-items: center;
  padding-left: 16px;
  margin-right: 16px;
  max-width: 200px;
  height: 100%;
  gap: 6px;
  flex-shrink: 0;
}

.app-switcher {
  display: flex;
  align-items: center;
  justify-content: center;
  width: 24px;
  height: 24px;
  color: #6b7280;
  cursor: pointer;
  transition: color 0.15s;
  flex-shrink: 0;
}
.app-switcher:hover { color: #111827; }

.misa-logo {
  flex-shrink: 0;
  background-image: url('../assets/images/qtsx_icon.svg');
  background-position: -8px -217px;
  width: 33px;
  height: 34px;
}

.module-name {
  font-size: 18px;
  font-weight: 700;
  color: #111827;
  white-space: nowrap;
}

.company-dropdown {
  display: flex;
  align-items: center;
  gap: 6px;
  margin-left: 16px;
  padding: 4px 10px;
  border-radius: 6px;
  cursor: pointer;
  transition: background 0.15s;
}
.company-dropdown:hover { background: #f3f4f6; }

.company-name {
  font-size: 13px;
  color: #374151;
  font-weight: 500;
  white-space: nowrap;
}

.company-chevron {
  font-size: 11px;
  color: #6b7280;
}

/* ===== RIGHT ===== */
.header-right {
  display: flex;
  align-items: center;
  gap: 2px;
}

.hdr-icon {
  width: 36px;
  height: 36px;
  display: flex;
  align-items: center;
  justify-content: center;
  border-radius: 8px;
  color: #6b7280;
  font-size: 16px;
  cursor: pointer;
  transition: all 0.15s;
}
.hdr-icon:hover {
  background: #f3f4f6;
  color: #111827;
}

.hdr-dashed-circle {
  width: 30px;
  height: 30px;
  border: 1.5px dashed #9ca3af;
  border-radius: 50%;
  font-size: 13px;
  color: #6b7280;
  margin-right: 2px;
}
.hdr-dashed-circle:hover {
  border-color: #6b7280;
  background: #f3f4f6;
  color: #111827;
}

.hdr-sep {
  width: 1px;
  height: 22px;
  background: #e5e7eb;
  margin: 0 6px;
  flex-shrink: 0;
}

.hdr-icon--orange {
  color: #f97316;
}
.hdr-icon--orange:hover {
  background: #fff7ed;
  color: #ea580c;
}

.hdr-avatar {
  width: 34px;
  height: 34px;
  border-radius: 50%;
  background: #16a34a;
  display: flex;
  align-items: center;
  justify-content: center;
  cursor: pointer;
  margin-left: 6px;
  transition: box-shadow 0.15s;
  flex-shrink: 0;
}
.hdr-avatar:hover {
  box-shadow: 0 0 0 3px rgba(22, 163, 74, 0.25);
}
.hdr-avatar span {
  color: #fff;
  font-size: 12px;
  font-weight: 700;
  letter-spacing: 0.5px;
}
</style>
