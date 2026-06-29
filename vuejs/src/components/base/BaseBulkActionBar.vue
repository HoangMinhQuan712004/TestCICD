<template>
  <Transition name="bbab-fade">
    <div v-if="count > 0" class="bbab">
      <span class="bbab-info">
        {{ t('common.selected') }} <b>{{ count }}</b>
      </span>
      <button class="bbab-btn bbab-btn--neutral" @click="$emit('deselect')">
        {{ t('common.deselect') }}
      </button>
      <slot />
    </div>
  </Transition>
</template>

<script setup>
import { useI18n } from '@/locales/index.js'

const { t } = useI18n()

defineProps({
  count: { type: Number, default: 0 },
})

defineEmits(['deselect'])
</script>

<style scoped>
.bbab {
  display: flex;
  align-items: center;
  gap: 8px;
  flex: 1;
  overflow-x: auto;
}
.bbab-info   { font-size: 13px; color: #374151; white-space: nowrap; }
.bbab-info b { color: #1f2937; }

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

.bbab-fade-enter-active,
.bbab-fade-leave-active { transition: opacity 0.2s, transform 0.2s; }
.bbab-fade-enter-from,
.bbab-fade-leave-to     { opacity: 0; transform: translateX(-8px); }
</style>
