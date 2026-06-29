<template>
  <div class="bra-wrap">
    <BaseIconButton
      icon="fas fa-pencil-alt"
      variant="circle"
      :title="t('common.edit')"
      @click="$emit('edit')"
    />
    <BaseIconButton
      v-if="showMore"
      icon="fas fa-ellipsis-h"
      variant="circle"
      :title="t('common.viewMore')"
      @click="onMoreClick"
    />
    <slot />
  </div>
</template>

<script setup>
import BaseIconButton from './BaseIconButton.vue'
import { useI18n } from '@/locales/index.js'

const { t } = useI18n()

defineProps({
  showMore: { type: Boolean, default: true },
})

const emit = defineEmits(['edit', 'more'])

/** Phát kèm event để parent định vị menu theo button */
const onMoreClick = (e) => {
  e.stopPropagation()
  emit('more', e)
}
</script>

<style scoped>
.bra-wrap {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 4px;
  padding: 4px 8px;
}
</style>
