<template>
  <Teleport to="body">
    <div v-if="modelValue" class="bfm-backdrop" @click="close"></div>

    <Transition name="bfm-fade">
      <div
        v-if="modelValue"
        ref="popupEl"
        class="bfm-popup"
        :style="popupStyle"
        @click.stop="opsOpen = false"
        @keydown.esc="close"
      >
        <!-- Header -->
        <div class="bfm-header">
          <span class="bfm-title">{{ t('filter.label') }} {{ column?.title }}</span>
          <button class="bfm-close-btn" @click="close">
            <i class="fas fa-times"></i>
          </button>
        </div>

        <!-- Body -->
        <div class="bfm-body">
          <!-- SELECT type: combobox dropdown -->
          <template v-if="filterType === 'select'">
            <div class="bfm-op-wrap" ref="opWrapEl">
              <button class="bfm-op-box" @click.stop="toggleOps">
                <span :class="{ 'bfm-select-empty': !selectedLabel }">{{ selectedLabel }}</span>
                <i class="fas bfm-op-arrow" :class="opsOpen ? 'fa-chevron-up' : 'fa-chevron-down'"></i>
              </button>
              <div v-if="opsOpen" class="bfm-ops-list">
                <div
                  v-for="opt in column?.filterOptions ?? []"
                  :key="opt.value"
                  class="bfm-ops-item"
                  :class="{ 'bfm-ops-item--active': localSelected === String(opt.value) }"
                  @click="selectOption(String(opt.value))"
                >
                  <span>{{ opt.label }}</span>
                  <i v-if="localSelected === String(opt.value)" class="fas fa-check bfm-ops-check"></i>
                </div>
              </div>
            </div>
          </template>

          <!-- Các type còn lại: operator dropdown + input -->
          <template v-else>
            <!-- Operator selector -->
            <div class="bfm-op-wrap" ref="opWrapEl">
              <button class="bfm-op-box" @click.stop="toggleOps">
                <span>{{ currentOpLabel }}</span>
                <i class="fas bfm-op-arrow" :class="opsOpen ? 'fa-chevron-up' : 'fa-chevron-down'"></i>
              </button>

              <!-- Operator dropdown list (absolute inside popup) -->
              <div v-if="opsOpen" class="bfm-ops-list">
                <div
                  v-for="op in operators"
                  :key="op.value"
                  class="bfm-ops-item"
                  :class="{ 'bfm-ops-item--active': localOp === op.value }"
                  @click="selectOp(op.value)"
                >
                  <span>{{ op.label }}</span>
                  <i v-if="localOp === op.value" class="fas fa-check bfm-ops-check"></i>
                </div>
              </div>
            </div>

            <!-- Value input(s) -->
            <template v-if="localOp === 'between'">
              <div class="bfm-between-row">
                <input
                  ref="inputEl"
                  v-model="localValue"
                  :type="inputType"
                  class="bfm-input"
                  :placeholder="t('filter.from')"
                  @keyup.enter="apply"
                />
                <span class="bfm-between-sep">–</span>
                <input
                  v-model="localValue2"
                  :type="inputType"
                  class="bfm-input"
                  :placeholder="t('filter.to')"
                  @keyup.enter="apply"
                />
              </div>
            </template>
            <input
              v-else
              ref="inputEl"
              v-model="localValue"
              :type="inputType"
              class="bfm-input"
              :placeholder="t('filter.enterValue')"
              @keyup.enter="apply"
            />
          </template>
        </div>

        <!-- Footer -->
        <div class="bfm-footer">
          <button class="bfm-btn-clear" @click="onClear">{{ t('filter.clearShort') }}</button>
          <div class="bfm-btn-group">
            <button class="bfm-btn-cancel" @click="close">{{ t('common.cancel') }}</button>
            <button class="bfm-btn-apply" @click="apply">{{ t('common.apply') }}</button>
          </div>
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
  modelValue:  { type: Boolean, default: false },
  column:      { type: Object,  default: null },
  anchorRect:  { type: Object,  default: null },
  filterValue: { type: Object,  default: null },
})

const emit = defineEmits(['update:modelValue', 'filter', 'clear-filter'])

const popupEl  = ref(null)
const opWrapEl = ref(null)
const inputEl  = ref(null)
const opsOpen     = ref(false)
const localOp     = ref('contains')
const localValue  = ref('')
const localValue2 = ref('')
const localSelected = ref(null) // dùng cho filterType === 'select'

const filterType = computed(() => props.column?.filterType ?? 'text')

const selectedLabel = computed(() =>
  props.column?.filterOptions?.find((o) => String(o.value) === localSelected.value)?.label ?? ''
)

const selectOption = (val) => {
  localSelected.value = val
  opsOpen.value = false
}

const inputType = computed(() => {
  if (filterType.value === 'number') return 'number'
  if (filterType.value === 'date')   return 'date'
  return 'text'
})

const defaultOp = computed(() =>
  filterType.value === 'text' ? 'contains' : 'equals'
)

const operators = computed(() => {
  if (filterType.value === 'number') return [
    { value: 'equals',             label: t('filter.equals') },
    { value: 'greaterThan',        label: t('filter.greaterThan') },
    { value: 'greaterThanOrEqual', label: t('filter.greaterThanOrEqual') },
    { value: 'lessThan',           label: t('filter.lessThan') },
    { value: 'lessThanOrEqual',    label: t('filter.lessThanOrEqual') },
    { value: 'between',            label: t('filter.between') },
  ]
  if (filterType.value === 'date') return [
    { value: 'equals',        label: t('filter.equals') },
    { value: 'before',        label: t('filter.before') },
    { value: 'beforeOrEqual', label: t('filter.beforeOrEqual') },
    { value: 'after',         label: t('filter.after') },
    { value: 'afterOrEqual',  label: t('filter.afterOrEqual') },
    { value: 'between',       label: t('filter.between') },
  ]
  return [
    { value: 'other',       label: t('filter.other') },
    { value: 'contains',    label: t('filter.contains') },
    { value: 'notContains', label: t('filter.notContains') },
    { value: 'startsWith',  label: t('filter.startsWith') },
    { value: 'endsWith',    label: t('filter.endsWith') },
  ]
})

const currentOpLabel = computed(
  () => operators.value.find(o => o.value === localOp.value)?.label ?? t('filter.contains')
)

const popupStyle = computed(() => {
  if (!props.anchorRect) return { top: '100px', left: '100px' }
  const { bottom, left, right } = props.anchorRect
  const w = 300
  const vw = window.innerWidth
  let l = left
  if (l + w > vw - 8) l = Math.max(8, right - w)
  return {
    position: 'fixed',
    top:  `${bottom + 4}px`,
    left: `${l}px`,
    width:`${w}px`,
    zIndex: 99999,
  }
})

// Sync existing filter value on open
watch(
  () => [props.modelValue, props.filterValue],
  ([open]) => {
    if (!open) { opsOpen.value = false; return }
    const fv = props.filterValue
    if (filterType.value === 'select') {
      localSelected.value = fv?.values?.[0] ?? null
      return
    }
    localOp.value     = fv?.operator && fv.operator !== 'in' ? fv.operator : defaultOp.value
    localValue.value  = fv?.value  ?? ''
    localValue2.value = fv?.value2 ?? ''
    opsOpen.value = false
    nextTick(() => inputEl.value?.focus())
  },
  { immediate: true },
)

const close = () => {
  opsOpen.value = false
  emit('update:modelValue', false)
}

const toggleOps = () => { opsOpen.value = !opsOpen.value }

const selectOp = (val) => {
  localOp.value  = val
  opsOpen.value  = false
  nextTick(() => inputEl.value?.focus())
}

const apply = () => {
  if (filterType.value === 'select') {
    if (localSelected.value !== null) {
      emit('filter', {
        field:    props.column?.field,
        operator: 'in',
        values:   [localSelected.value],
        value:    '',
        value2:   '',
      })
    }
    close()
    return
  }
  emit('filter', {
    field:    props.column?.field,
    operator: localOp.value,
    value:    localValue.value,
    value2:   localValue2.value,
  })
  close()
}

const onClear = () => {
  if (filterType.value === 'select') {
    localSelected.value = null
    emit('clear-filter', props.column?.field)
    close()
    return
  }
  localValue.value  = ''
  localValue2.value = ''
  localOp.value     = defaultOp.value
  emit('clear-filter', props.column?.field)
  close()
}
</script>

<style scoped>
.bfm-backdrop {
  position: fixed;
  inset: 0;
  z-index: 99998;
  background: transparent;
}

.bfm-popup {
  background: #fff;
  border: 1px solid #e2e8f0;
  border-radius: 8px;
  box-shadow: 0 10px 30px rgba(0,0,0,0.15);
  overflow: visible;
}

/* Header */
.bfm-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 14px 16px 12px;
  border-bottom: 1px solid #f1f5f9;
}
.bfm-title {
  font-size: 14px;
  font-weight: 600;
  color: #1f2937;
}
.bfm-close-btn {
  width: 24px;
  height: 24px;
  border: none;
  background: none;
  cursor: pointer;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 12px;
  color: #9ca3af;
  border-radius: 4px;
  transition: all 0.15s;
  padding: 0;
}
.bfm-close-btn:hover {
  background: #f1f5f9;
  color: #374151;
}

/* Body */
.bfm-body {
  padding: 14px 16px 10px;
  display: flex;
  flex-direction: column;
  gap: 10px;
  position: relative;
}

/* Operator selector box */
.bfm-op-wrap {
  position: relative;
}
.bfm-op-box {
  width: 100%;
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 8px 12px;
  border: 1.5px solid #e2e8f0;
  border-radius: 4px;
  background: #fff;
  cursor: pointer;
  font-size: 13px;
  color: #1f2937;
  font-family: inherit;
  transition: border-color 0.15s;
  text-align: left;
}
.bfm-op-box:hover,
.bfm-op-box:focus {
  border-color: #00b594;
  outline: none;
}
.bfm-op-arrow {
  font-size: 11px;
  color: #6b7280;
  flex-shrink: 0;
}

/* Operator dropdown list */
.bfm-ops-list {
  position: absolute;
  top: calc(100% + 2px);
  left: 0;
  right: 0;
  background: #fff;
  border: 1px solid #e2e8f0;
  border-radius: 6px;
  box-shadow: 0 8px 24px rgba(0,0,0,0.12);
  z-index: 100001;
  overflow: hidden;
}
.bfm-ops-item {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 9px 14px;
  font-size: 13px;
  color: #374151;
  cursor: pointer;
  transition: background 0.1s;
}
.bfm-ops-item:hover {
  background: #f0fdf4;
}
.bfm-ops-item--active {
  background: #f0fdf4;
  color: #059669;
  font-weight: 500;
}
.bfm-ops-check {
  font-size: 11px;
  color: #00b594;
}

/* Value input */
.bfm-input {
  width: 100%;
  padding: 8px 12px;
  border: 1.5px solid #e2e8f0;
  border-radius: 4px;
  font-size: 13px;
  color: #1f2937;
  outline: none;
  box-sizing: border-box;
  font-family: inherit;
  transition: border-color 0.15s, box-shadow 0.15s;
}
.bfm-input:focus {
  border-color: #00b594;
  box-shadow: 0 0 0 3px rgba(0,181,148,0.12);
}
.bfm-input::placeholder {
  color: #9ca3af;
}

/* Between row */
.bfm-between-row {
  display: flex;
  align-items: center;
  gap: 6px;
}
.bfm-between-row .bfm-input {
  flex: 1;
  min-width: 0;
}
.bfm-between-sep {
  font-size: 13px;
  color: #9ca3af;
  flex-shrink: 0;
}

/* Footer */
.bfm-footer {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 10px 16px 14px;
  gap: 8px;
  border-top: 1px solid #f1f5f9;
}
.bfm-btn-group {
  display: flex;
  gap: 8px;
}

.bfm-btn-clear {
  font-size: 13px;
  font-weight: 500;
  color: #6b7280;
  background: none;
  border: none;
  cursor: pointer;
  padding: 7px 0;
  font-family: inherit;
  transition: color 0.15s;
}
.bfm-btn-clear:hover {
  color: #374151;
}

.bfm-btn-cancel {
  font-size: 13px;
  font-weight: 500;
  color: #374151;
  background: #fff;
  border: 1.5px solid #e2e8f0;
  cursor: pointer;
  padding: 7px 16px;
  border-radius: 4px;
  font-family: inherit;
  transition: border-color 0.15s;
}
.bfm-btn-cancel:hover {
  border-color: #94a3b8;
}

.bfm-btn-apply {
  font-size: 13px;
  font-weight: 600;
  color: #fff;
  background: #00b594;
  border: none;
  cursor: pointer;
  padding: 7px 18px;
  border-radius: 4px;
  font-family: inherit;
  transition: background 0.15s;
}
.bfm-btn-apply:hover {
  background: #009d81;
}

/* Select combobox — placeholder khi chưa chọn */
.bfm-select-empty {
  color: #9ca3af;
}

/* Animation */
.bfm-fade-enter-active,
.bfm-fade-leave-active { transition: opacity 0.12s, transform 0.12s; }
.bfm-fade-enter-from,
.bfm-fade-leave-to    { opacity: 0; transform: translateY(-4px); }
</style>
