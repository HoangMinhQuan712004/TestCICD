<template>
  <Teleport to="body">
    <Transition name="bcxm-fade">
      <div
        v-if="modelValue"
        ref="menuEl"
        class="bcxm-menu"
        :style="menuStyle"
        @click.stop
      >
        <div
          v-for="(item, idx) in items"
          :key="idx"
          :class="['bcxm-item', { 'bcxm-item--danger': item.danger }]"
          @click="onItemClick(item)"
        >
          <i v-if="item.icon" :class="item.icon"></i>
          <span>{{ item.label }}</span>
        </div>
      </div>
    </Transition>
  </Teleport>
</template>

<script setup>
import { ref, computed, watch, onBeforeUnmount } from 'vue'

const props = defineProps({
  modelValue: { type: Boolean, default: false },
  /** Danh sách item: [{ icon, label, action, danger }] */
  items:      { type: Array, default: () => [] },
  /** Anchor element rect — menu sẽ neo bên dưới, right-align */
  anchorRect: { type: Object, default: null },
  /** Chiều rộng menu */
  width:      { type: Number, default: 180 },
})

const emit = defineEmits(['update:modelValue'])

const menuEl = ref(null)

const menuStyle = computed(() => {
  if (!props.anchorRect) return { top: '100px', left: '100px' }
  const { top, bottom, right } = props.anchorRect
  const vw = window.innerWidth
  const vh = window.innerHeight

  // Ước tính chiều cao menu: mỗi item ~38px + padding trên/dưới 12px
  const estimatedHeight = props.items.length * 38 + 12

  let left = Math.max(8, right - props.width)
  if (left + props.width > vw - 8) left = vw - props.width - 8

  // Không đủ chỗ bên dưới → mở lên trên
  const openUpward = bottom + 4 + estimatedHeight > vh - 8

  return {
    top:   openUpward ? `${top - estimatedHeight - 4}px` : `${bottom + 4}px`,
    left:  `${left}px`,
    width: `${props.width}px`,
  }
})

const onItemClick = (item) => {
  if (typeof item.action === 'function') item.action()
  emit('update:modelValue', false)
}

const close = () => emit('update:modelValue', false)

// Đóng khi click ngoài
const onDocClick = () => { if (props.modelValue) close() }

watch(() => props.modelValue, (open) => {
  if (open) {
    // gán handler ở next tick để tránh click hiện tại đóng menu luôn
    setTimeout(() => document.addEventListener('click', onDocClick), 0)
  } else {
    document.removeEventListener('click', onDocClick)
  }
})

onBeforeUnmount(() => document.removeEventListener('click', onDocClick))
</script>

<style scoped>
.bcxm-menu {
  position: fixed;
  background: #fff;
  border: 1px solid #e2e8f0;
  border-radius: 8px;
  padding: 6px 0;
  box-shadow: 0 10px 30px rgba(0,0,0,0.14);
  z-index: 99999;
}
.bcxm-item {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 9px 16px;
  font-size: 13px;
  color: #1f2937;
  cursor: pointer;
  transition: background 0.12s;
}
.bcxm-item i { width: 14px; text-align: center; color: #6b7280; }
.bcxm-item:hover { background: #f0fdf4; color: #059669; }
.bcxm-item:hover i { color: #059669; }

.bcxm-item--danger        { color: #ef4444; }
.bcxm-item--danger i      { color: #ef4444; }
.bcxm-item--danger:hover  { background: #fef2f2; color: #dc2626; }
.bcxm-item--danger:hover i{ color: #dc2626; }

.bcxm-fade-enter-active,
.bcxm-fade-leave-active { transition: opacity 0.1s, transform 0.1s; }
.bcxm-fade-enter-from,
.bcxm-fade-leave-to     { opacity: 0; transform: translateY(-4px); }
</style>
