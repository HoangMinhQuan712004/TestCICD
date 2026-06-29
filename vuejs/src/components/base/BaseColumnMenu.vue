<template>
  <Teleport to="body">
    <div v-if="modelValue" class="bcm-backdrop" @click="close"></div>

    <Transition name="bcm-fade">
      <div
        v-if="modelValue"
        ref="menuEl"
        class="bcm-popup"
        :style="popupStyle"
        @click.stop
      >
        <!-- Search box -->
        <div class="bcm-search-row">
          <i class="fas fa-search bcm-search-icon"></i>
          <input
            ref="searchEl"
            v-model="searchVal"
            type="text"
            class="bcm-search-input"
            :placeholder="t('common.search')"
            @keyup.enter="onQuickFilter"
          />
        </div>

        <!-- Sort items -->
        <div
          class="bcm-item"
          :class="{ 'bcm-item--active': currentSortDir === null }"
          @click="onSort(null)"
        >
          <span class="bcm-icon"><i class="fas fa-ban"></i></span>
          <span>{{ t('column.sortNone') }}</span>
        </div>
        <div
          class="bcm-item"
          :class="{ 'bcm-item--active': currentSortDir === 'asc' }"
          @click="onSort('asc')"
        >
          <span class="bcm-icon"><i class="fas fa-arrow-up"></i></span>
          <span>{{ t('column.sortAsc') }}</span>
        </div>
        <div
          class="bcm-item"
          :class="{ 'bcm-item--active': currentSortDir === 'desc' }"
          @click="onSort('desc')"
        >
          <span class="bcm-icon"><i class="fas fa-arrow-down"></i></span>
          <span>{{ t('column.sortDesc') }}</span>
        </div>

        <div class="bcm-divider"></div>

        <!-- Pin items -->
        <div class="bcm-item" @click="onPin">
          <span class="bcm-icon"><i class="fas fa-thumbtack"></i></span>
          <span>{{ t('column.pin') }}</span>
        </div>
        <div class="bcm-item" @click="onUnpin">
          <span class="bcm-icon bcm-icon-unpin">
            <i class="fas fa-thumbtack"></i>
            <span class="bcm-slash"></span>
          </span>
          <span>{{ t('column.unpin') }}</span>
        </div>
      </div>
    </Transition>
  </Teleport>
</template>

<script setup>
import { ref, computed, watch, nextTick } from 'vue'
import { useI18n } from '@/locales/index.js'

const { t } = useI18n()

const props = defineProps({
  modelValue:    { type: Boolean, default: false },
  column:        { type: Object,  default: null },
  anchorRect:    { type: Object,  default: null },
  currentSortDir:{ type: String,  default: null }, // 'asc' | 'desc' | null
})

const emit = defineEmits([
  'update:modelValue',
  'sort',        // { field, direction }  direction=null → xóa sort
  'pin',         // { field }
  'unpin',       // { field }
  'quick-filter',// { field, value }
])

const menuEl  = ref(null)
const searchEl = ref(null)
const searchVal = ref('')

const popupStyle = computed(() => {
  if (!props.anchorRect) return { top: '100px', left: '100px' }
  const { bottom, left, right } = props.anchorRect
  const menuWidth = 200
  const vw = window.innerWidth
  let l = left
  if (l + menuWidth > vw - 8) l = Math.max(8, right - menuWidth)
  return {
    position: 'fixed',
    top:  `${bottom + 2}px`,
    left: `${l}px`,
    width:`${menuWidth}px`,
    zIndex: 99999,
  }
})

watch(() => props.modelValue, (open) => {
  if (open) {
    searchVal.value = ''
    nextTick(() => searchEl.value?.focus())
  }
})

const close = () => emit('update:modelValue', false)

const onSort = (direction) => {
  emit('sort', { field: props.column?.field, direction })
  close()
}

const onPin = () => {
  emit('pin', { field: props.column?.field })
  close()
}

const onUnpin = () => {
  emit('unpin', { field: props.column?.field })
  close()
}

const onQuickFilter = () => {
  if (searchVal.value.trim()) {
    emit('quick-filter', { field: props.column?.field, value: searchVal.value.trim() })
  }
  close()
}
</script>

<style scoped>
.bcm-backdrop {
  position: fixed;
  inset: 0;
  z-index: 99998;
}

.bcm-popup {
  background: #fff;
  border: 1px solid #e2e8f0;
  border-radius: 6px;
  box-shadow: 0 8px 24px rgba(0,0,0,0.14);
  overflow: hidden;
  padding: 6px 0;
}

/* Search row */
.bcm-search-row {
  display: flex;
  align-items: center;
  gap: 6px;
  margin: 2px 8px 6px;
  padding: 6px 10px;
  border: 1px solid #e2e8f0;
  border-radius: 4px;
  background: #fff;
  transition: border-color 0.15s;
}
.bcm-search-row:focus-within {
  border-color: #00b594;
}
.bcm-search-icon {
  font-size: 12px;
  color: #9ca3af;
  flex-shrink: 0;
}
.bcm-search-input {
  flex: 1;
  border: none;
  outline: none;
  font-size: 13px;
  color: #1f2937;
  background: transparent;
  font-family: inherit;
  min-width: 0;
}
.bcm-search-input::placeholder {
  color: #9ca3af;
}

/* Items */
.bcm-item {
  display: flex;
  align-items: center;
  gap: 10px;
  padding: 8px 14px;
  font-size: 13px;
  color: #374151;
  cursor: pointer;
  transition: background 0.1s;
  user-select: none;
}
.bcm-item:hover {
  background: #f0fdf4;
  color: #059669;
}
.bcm-item--active {
  color: #00b594;
  font-weight: 500;
}
.bcm-item--active .bcm-icon {
  color: #00b594;
}

.bcm-icon {
  width: 16px;
  text-align: center;
  font-size: 12px;
  color: #6b7280;
  flex-shrink: 0;
}

/* Unpin icon: thumbtack with diagonal slash */
.bcm-icon-unpin {
  position: relative;
  display: inline-flex;
  align-items: center;
  justify-content: center;
}
.bcm-slash {
  position: absolute;
  left: -3px;
  top: 50%;
  width: 22px;
  height: 1.5px;
  background: currentColor;
  transform: rotate(-45deg);
  transform-origin: center;
  pointer-events: none;
}

/* Divider */
.bcm-divider {
  height: 1px;
  background: #f1f5f9;
  margin: 4px 0;
}

/* Animation */
.bcm-fade-enter-active,
.bcm-fade-leave-active { transition: opacity 0.1s, transform 0.1s; }
.bcm-fade-enter-from,
.bcm-fade-leave-to    { opacity: 0; transform: translateY(-4px); }
</style>
