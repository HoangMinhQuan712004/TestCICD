<template>
  <div v-if="modelValue" class="dialog-overlay" @click.self="$emit('update:modelValue', false)">
    <div class="dialog-container">
      <div class="dialog-header">
        <h3 class="dialog-title">{{ title }}</h3>
        <div class="dialog-close" @click="$emit('update:modelValue', false)">
          <i class="fas fa-times"></i>
        </div>
      </div>
      <div class="dialog-body">
        <div class="dialog-content-inner">
          <div class="dialog-icon-wrapper" :class="`dialog-${type}`">
            <i class="fas" :class="getIcon"></i>
          </div>
          <div class="dialog-message">
            <p v-if="message">{{ message }}</p>
            <slot></slot>
          </div>
        </div>
      </div>
      <div class="dialog-footer">
        <button v-if="!hideCancel" class="btn btn-secondary" @click="$emit('update:modelValue', false)">{{ cancelText }}</button>
        <button class="btn" :class="`btn-${type === 'danger' ? 'danger' : 'primary'}`" @click="$emit('confirm')">
          {{ confirmText }}
        </button>
      </div>
    </div>
  </div>
</template>

<script setup>
import { computed } from 'vue'

const props = defineProps({
  modelValue: Boolean,
  title: { type: String, default: 'Thông báo' },
  message: String,
  type: { type: String, default: 'info' }, // info, warning, danger, success
  confirmText: { type: String, default: 'Xác nhận' },
  cancelText: { type: String, default: 'Hủy' },
  hideCancel: { type: Boolean, default: false },
})

const emit = defineEmits(['update:modelValue', 'confirm'])

const getIcon = computed(() => {
  switch (props.type) {
    case 'danger': return 'fa-exclamation-triangle'
    case 'warning': return 'fa-exclamation-circle'
    case 'success': return 'fa-check-circle'
    default: return 'fa-info-circle'
  }
})
</script>

<style scoped>
.dialog-overlay {
  position: fixed;
  top: 0; left: 0; right: 0; bottom: 0;
  background: rgba(0, 0, 0, 0.5);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 11000;
}

.dialog-container {
  background: white;
  width: 450px;
  border-radius: 8px;
  box-shadow: 0 20px 25px -5px rgba(0, 0, 0, 0.1), 0 10px 10px -5px rgba(0, 0, 0, 0.04);
  overflow: hidden;
}

.dialog-header {
  padding: 16px 20px;
  display: flex;
  justify-content: space-between;
  align-items: center;
  border-bottom: 1px solid #E5E7EB;
}

.dialog-title {
  font-size: 18px;
  font-weight: 700;
  color: #111827;
}

.dialog-close {
  color: #9CA3AF;
  cursor: pointer;
}

.dialog-body {
  padding: 24px 20px;
}

.dialog-content-inner {
  display: flex;
  gap: 16px;
  align-items: flex-start;
}

.dialog-icon-wrapper {
  width: 40px;
  height: 40px;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;
  font-size: 20px;
}

.dialog-danger { background: #FEE2E2; color: #EF4444; }
.dialog-warning { background: #FEF3C7; color: #F59E0B; }
.dialog-info { background: #DBEAFE; color: #3B82F6; }
.dialog-success { background: #D1FAE5; color: #10B981; }

.dialog-message {
  font-size: 14px;
  color: #4B5563;
  line-height: 1.5;
}

.dialog-footer {
  padding: 12px 20px;
  background: #F9FAFB;
  display: flex;
  justify-content: flex-end;
  gap: 12px;
}
</style>
