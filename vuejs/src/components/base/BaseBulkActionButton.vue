<template>
  <button :class="['bbab-btn', `bbab-btn--${tone}`]" @click="$emit('click', $event)">
    <i v-if="icon" :class="icon"></i>
    <slot />
  </button>
</template>

<script setup>
defineProps({
  icon: { type: String, default: '' },
  /** 'neutral' | 'success' | 'warning' | 'danger' */
  tone: { type: String, default: 'neutral' },
})
defineEmits(['click'])
</script>

<style scoped>
.bbab-btn {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  font-size: 13px;
  font-weight: 500;
  border: none;
  background: none;
  cursor: pointer;
  padding: 4px 4px;
  border-radius: 4px;
  white-space: nowrap;
  font-family: inherit;
  transition: color 0.15s;
}
.bbab-btn--neutral { color: #6b7280; }
.bbab-btn--neutral:hover { color: #374151; }
.bbab-btn--success { color: #059669; }
.bbab-btn--success:hover { color: #047857; }
.bbab-btn--warning { color: #d97706; }
.bbab-btn--warning:hover { color: #b45309; }
.bbab-btn--danger  { color: #ef4444; }
.bbab-btn--danger:hover  { color: #dc2626; text-decoration: underline; }
</style>
