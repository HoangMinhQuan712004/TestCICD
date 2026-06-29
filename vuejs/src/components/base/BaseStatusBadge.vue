<template>
  <span :class="['bsb-badge', `bsb-badge--${tone}`]">{{ label }}</span>
</template>

<script setup>
import { computed } from 'vue'

const props = defineProps({
  /** Giá trị status — so sánh với activeValue để chọn tone */
  value:        { type: [Number, String, Boolean], default: null },
  /** Giá trị tương ứng "active" (mặc định: 1) */
  activeValue:  { type: [Number, String, Boolean], default: 1 },
  /** Text khi active */
  activeText:   { type: String, default: '' },
  /** Text khi inactive */
  inactiveText: { type: String, default: '' },
})

const isActive = computed(() => props.value === props.activeValue)
const tone     = computed(() => (isActive.value ? 'success' : 'danger'))
const label    = computed(() => (isActive.value ? props.activeText : props.inactiveText))
</script>

<style scoped>
.bsb-badge {
  display: inline-block;
  padding: 2px 10px;
  border-radius: 20px;
  font-size: 12px;
  font-weight: 500;
  white-space: nowrap;
}
.bsb-badge--success { background: #dcfce7; color: #15803d; }
.bsb-badge--danger  { background: #fee2e2; color: #b91c1c; }
.bsb-badge--neutral { background: #f1f5f9; color: #475569; }
.bsb-badge--warning { background: #fef3c7; color: #b45309; }
</style>
