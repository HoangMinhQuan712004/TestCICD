<template>
  <div class="base-page">
    <!-- Page Header -->
    <div class="base-page__header">
      <h2 class="base-page__title">{{ title }}</h2>
      <MButton v-if="showAddBtn" type="primary" @click="$emit('add')">
        <template #icon-left><i class="fas fa-plus"></i></template>
        Thêm
      </MButton>
    </div>

    <!-- Slot: nếu có nội dung thực thì hiển thị slot, chưa có thì hiển thị placeholder -->
    <slot>
      <div class="base-page__placeholder">
        <div class="placeholder-icon">
          <i :class="icon"></i>
        </div>
        <p class="placeholder-title">{{ title }}</p>
        <p class="placeholder-desc">Tính năng đang được phát triển. Vui lòng quay lại sau.</p>
      </div>
    </slot>
  </div>
</template>

<script setup>
import MButton from '@/components/base/MButton.vue'

defineProps({
  title:      { type: String,  default: 'Trang' },
  icon:       { type: String,  default: 'fas fa-layer-group' },
  showAddBtn: { type: Boolean, default: false },
})

defineEmits(['add'])
</script>

<style scoped>
.base-page {
  padding: 24px;
}

.base-page__header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 20px;
}

.base-page__title {
  font-size: 20px;
  font-weight: 700;
  color: #1f2937;
}

/* Placeholder */
.base-page__placeholder {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 80px 24px;
  background: #fff;
  border-radius: 12px;
  border: 1px dashed #d1d5db;
  color: #9ca3af;
  text-align: center;
}

.placeholder-icon {
  width: 72px;
  height: 72px;
  border-radius: 50%;
  background: #f3f4f6;
  display: flex;
  align-items: center;
  justify-content: center;
  margin-bottom: 16px;
}

.placeholder-icon i {
  font-size: 28px;
  color: #d1d5db;
}

.placeholder-title {
  font-size: 16px;
  font-weight: 600;
  color: #6b7280;
  margin-bottom: 6px;
}

.placeholder-desc {
  font-size: 13px;
  color: #9ca3af;
}
</style>
