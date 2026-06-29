<template>
  <BaseTooltip :content="title">
    <button
      :class="['bib', `bib--${variant}`]"
      :disabled="disabled"
      @click="$emit('click', $event)"
    >
      <i v-if="icon" :class="icon"></i>
      <slot />
    </button>
  </BaseTooltip>
</template>

<script setup>
import BaseTooltip from './BaseTooltip.vue'

defineProps({
  icon:    { type: String,  default: '' },
  title:   { type: String,  default: '' },
  variant: { type: String,  default: 'default' }, // 'default' | 'circle' | 'ghost'
  disabled:{ type: Boolean, default: false },
})

defineEmits(['click'])
</script>

<style scoped>
.bib {
  cursor: pointer;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  font-size: 13px;
  font-family: inherit;
  transition: all 0.15s;
}
.bib:disabled { opacity: 0.5; cursor: not-allowed; }

/* Default: vuông, viền, dùng cho toolbar (refresh / export) */
.bib--default {
  width: 32px;
  height: 32px;
  border: 1px solid #e2e8f0;
  border-radius: 4px;
  background: #fff;
  color: #6b7280;
}
.bib--default:hover:not(:disabled) {
  border-color: #00b594;
  color: #00b594;
}

/* Circle: tròn, không viền — dùng cho row actions (edit, more) */
.bib--circle {
  width: 28px;
  height: 28px;
  border-radius: 50%;
  border: 1px solid transparent;
  background: transparent;
  color: #6b7280;
  font-size: 12px;
}
.bib--circle:hover:not(:disabled) {
  background: #fff;
  border-color: #cbd5e1;
  color: #1f2937;
  box-shadow: 0 1px 3px rgba(0,0,0,0.06);
}

/* Ghost: text-only, không nền — dùng trong bulk action bar */
.bib--ghost {
  border: none;
  background: none;
  padding: 4px 4px;
  border-radius: 4px;
  color: #6b7280;
  font-weight: 500;
  gap: 6px;
}
.bib--ghost:hover:not(:disabled) { color: #374151; }
</style>
