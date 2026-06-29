<template>
  <div class="bdp-wrapper" :class="{ 'bdp-invalid': !!errorMsg, 'bdp-disabled': disabled }">
    <label v-if="label" class="bdp-label" :class="{ 'bdp-required': required }">
      {{ label }}
    </label>
    <div class="bdp-input-wrap">
      <input
        ref="inputEl"
        :type="showTime ? 'datetime-local' : 'date'"
        class="bdp-input"
        :value="inputValue"
        :min="minDateStr"
        :max="computedMaxStr"
        :required="required"
        :disabled="disabled"
        :placeholder="placeholder"
        @input="onInput"
        @blur="onBlur"
        @change="onChange"
      />
      <i class="far fa-calendar-alt bdp-icon"></i>
    </div>
    <div v-if="errorMsg" class="bdp-error">
      <i class="fas fa-exclamation-circle"></i> {{ errorMsg }}
    </div>
  </div>
</template>

<script setup>
import { ref, computed, watch } from 'vue'
import { dateNotFuture, dateTimeNotFuture } from '@/utils/validators.js'
import { useI18n } from '@/locales/index.js'

const { t } = useI18n()

const props = defineProps({
  modelValue: { type: String, default: '' },
  label: { type: String, default: '' },
  placeholder: { type: String, default: '' },
  required: { type: Boolean, default: false },
  disabled: { type: Boolean, default: false },
  /** Format to use: 'date' | 'datetime' */
  showTime: { type: Boolean, default: false },
  /** If true, maxDate is automatically set to today (cannot pick future date) */
  notFuture: { type: Boolean, default: false },
  /** Explicit min date (ISO string or Date) */
  minDate: { type: [String, Date], default: null },
  /** Explicit max date (ISO string or Date) */
  maxDate: { type: [String, Date], default: null },
  /** External error message */
  externalError: { type: String, default: '' },
})

const emit = defineEmits(['update:modelValue', 'change', 'error'])

const inputEl = ref(null)
const internalError = ref('')

const errorMsg = computed(() => props.externalError || internalError.value)

// ===== Date helpers =====
const toIsoDate = (d) => {
  if (!d) return ''
  const date = d instanceof Date ? d : new Date(d)
  if (isNaN(date.getTime())) return ''
  const Y = date.getFullYear()
  const M = String(date.getMonth() + 1).padStart(2, '0')
  const D = String(date.getDate()).padStart(2, '0')
  return `${Y}-${M}-${D}`
}

const toIsoDatetime = (d) => {
  if (!d) return ''
  const date = d instanceof Date ? d : new Date(d)
  if (isNaN(date.getTime())) return ''
  return date.toISOString().slice(0, 16) // "YYYY-MM-DDTHH:mm"
}

const todayStr = computed(() => toIsoDate(new Date()))
const nowStr = computed(() => toIsoDatetime(new Date()))

const computedMaxStr = computed(() => {
  if (props.notFuture) return props.showTime ? nowStr.value : todayStr.value
  if (props.maxDate) return props.showTime ? toIsoDatetime(props.maxDate) : toIsoDate(props.maxDate)
  return undefined
})

const minDateStr = computed(() => {
  if (!props.minDate) return undefined
  return props.showTime ? toIsoDatetime(props.minDate) : toIsoDate(props.minDate)
})

const inputValue = computed(() => {
  if (!props.modelValue) return ''
  if (props.showTime) return toIsoDatetime(props.modelValue)
  return toIsoDate(props.modelValue)
})

// ===== Validate =====
const validate = (val) => {
  if (props.required && !val) {
    return t('validate.required')
  }
  if (val && props.notFuture) {
    const err = props.showTime ? dateTimeNotFuture(val) : dateNotFuture(val)
    if (err) return err
  }
  if (val && props.maxDate) {
    const d = new Date(val)
    const maxD = new Date(props.maxDate)
    if (!isNaN(d.getTime()) && !isNaN(maxD.getTime()) && d > maxD) {
      return t('validate.dateNotFuture')
    }
  }
  return ''
}

const onInput = (e) => {
  const val = e.target.value
  internalError.value = ''
  emit('update:modelValue', val)
}

const onChange = (e) => {
  const val = e.target.value
  const err = validate(val)
  internalError.value = err
  emit('error', err)
  emit('change', val)
  emit('update:modelValue', val)
}

const onBlur = (e) => {
  const val = e.target.value
  const err = validate(val)
  internalError.value = err
  emit('error', err)
}

/** Trigger validate externally (call from parent on submit). */
const triggerValidate = () => {
  const val = inputEl.value?.value ?? props.modelValue ?? ''
  const err = validate(val)
  internalError.value = err
  emit('error', err)
  return err
}

watch(() => props.externalError, (v) => {
  if (v) internalError.value = ''
})

defineExpose({ triggerValidate, focus: () => inputEl.value?.focus() })
</script>

<style scoped>
.bdp-wrapper { display: flex; flex-direction: column; gap: 4px; width: 100%; }

.bdp-label {
  font-size: 13px;
  font-weight: 500;
  color: #374151;
}
.bdp-required::after {
  content: ' *';
  color: #ef4444;
}

.bdp-input-wrap {
  position: relative;
  display: flex;
  align-items: center;
}

.bdp-input {
  width: 100%;
  padding: 7px 32px 7px 10px;
  border: 1px solid #e2e8f0;
  border-radius: 4px;
  font-size: 13px;
  color: #1f2937;
  background: #fff;
  outline: none;
  box-sizing: border-box;
  transition: border-color 0.15s;
  font-family: inherit;
}
.bdp-input:focus { border-color: #00b594; }
.bdp-input::-webkit-calendar-picker-indicator { opacity: 0; cursor: pointer; }
.bdp-input:disabled { background: #f9fafb; color: #9ca3af; cursor: not-allowed; }

.bdp-invalid .bdp-input { border-color: #ef4444; }
.bdp-invalid .bdp-input:focus { border-color: #ef4444; box-shadow: 0 0 0 2px rgba(239,68,68,0.15); }

.bdp-icon {
  position: absolute;
  right: 10px;
  color: #94a3b8;
  font-size: 13px;
  pointer-events: none;
}

.bdp-error {
  font-size: 12px;
  color: #ef4444;
  display: flex;
  align-items: center;
  gap: 4px;
  line-height: 1.4;
}
</style>
