<template>
  <div v-if="split" class="btn-split-container">
    <button :class="['mbtn', `mbtn-${type}`]" :type="nativeType" @click="$emit('click')">
      <slot name="icon-left"></slot>
      <slot></slot>
    </button>
    <div class="mbtn-divider"></div>
    <button :class="['mbtn-arrow', `mbtn-${type}`]" @click="$emit('arrow-click')">
      <i class="fas fa-chevron-down" style="font-size: 10px;"></i>
    </button>
  </div>
  <button v-else :class="['mbtn', `mbtn-${type}`]" :type="nativeType" @click="$emit('click')">
    <slot name="icon-left"></slot>
    <slot></slot>
    <slot name="icon-right"></slot>
  </button>
</template>

<script setup>
defineProps({
  type: { type: String, default: 'primary' }, // primary, secondary, danger
  nativeType: { type: String, default: 'button' },
  split: { type: Boolean, default: false },
})

defineEmits(['click', 'arrow-click'])
</script>

<style scoped>
.btn-split-container {
  display: inline-flex;
  align-items: center;
  border-radius: 4px;
  overflow: hidden;
}
.btn-split-container .mbtn {
  border-radius: 4px 0 0 4px;
  border-right: none;
}

.mbtn-divider {
  width: 1px;
  height: 22px;
  background: rgba(255, 255, 255, 0.3);
}
.mbtn-secondary + .mbtn-divider { background: rgba(0, 0, 0, 0.1); }

.mbtn-arrow {
  height: 32px;
  padding: 0 10px;
  border: none;
  cursor: pointer;
  display: flex;
  align-items: center;
  justify-content: center;
  transition: background 0.15s;
  border-radius: 0 4px 4px 0;
}

/* ===== Base button ===== */
.mbtn {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 6px;
  height: 32px;
  padding: 0 16px;
  border-radius: 4px;
  font-size: 13px;
  font-weight: 600;
  font-family: inherit;
  cursor: pointer;
  border: 1px solid transparent;
  transition: background 0.15s, border-color 0.15s, color 0.15s;
  white-space: nowrap;
  line-height: 1;
}

/* Primary = teal green (matches design) */
.mbtn-primary { background-color: #00b594; color: #fff; border-color: #00b594; }
.mbtn-primary:hover { background-color: #009d81; border-color: #009d81; }
.mbtn-primary:active { background-color: #00876e; border-color: #00876e; }

.mbtn-arrow.mbtn-primary { background-color: #00b594; color: #fff; border-left: 1px solid rgba(255,255,255,0.25); }
.mbtn-arrow.mbtn-primary:hover { background-color: #009d81; }

/* Secondary = white with border */
.mbtn-secondary { background: #fff; border-color: #d1d5db; color: #374151; }
.mbtn-secondary:hover { border-color: #00b594; color: #00b594; }

.mbtn-arrow.mbtn-secondary { background: #fff; color: #374151; border-left: 1px solid #d1d5db; }
.mbtn-arrow.mbtn-secondary:hover { border-color: #00b594; color: #00b594; }

/* Danger */
.mbtn-danger { background: #ef4444; color: #fff; border-color: #ef4444; }
.mbtn-danger:hover { background: #dc2626; border-color: #dc2626; }

.mbtn :slotted(i) { font-size: 12px; }
</style>
