<template>
  <!-- Main Modal Overlay -->
  <div v-if="modelValue" class="ws-overlay" @click.self="handleClose" @keydown.ctrl.s.prevent="handleSave">
    <div class="ws-modal">
      <!-- HEADER -->
      <div class="ws-header">
        <h2 class="ws-title">{{ isEdit ? t('workShift.editTitle') : t('workShift.addTitle') }}</h2>
        <div class="ws-header-actions">
          <BaseTooltip :content="t('common.help')">
            <i class="far fa-question-circle ws-help-icon"></i>
          </BaseTooltip>
          <BaseTooltip :content="t('common.close')">
            <i class="fas fa-times ws-close-icon" @click="handleClose"></i>
          </BaseTooltip>
        </div>
      </div>

      <!-- BODY -->
      <div class="ws-body">
        <!-- Mã ca -->
        <div class="ws-field-row">
          <label class="ws-label ws-required">{{ t('workShift.fields.shiftCode') }}</label>
          <div class="ws-input-wrap" :class="{ 'ws-invalid': errors.shiftCode }">
            <input
              ref="firstInput"
              v-model="formData.shiftCode"
              type="text"
              class="ws-input"
              placeholder=""
              maxlength="20"
              @blur="validateField('shiftCode')"
              @input="errors.shiftCode = ''"
            />
            <span v-if="errors.shiftCode" class="ws-field-error">{{ errors.shiftCode }}</span>
          </div>
        </div>

        <!-- Tên ca -->
        <div class="ws-field-row">
          <label class="ws-label ws-required">{{ t('workShift.fields.shiftName') }}</label>
          <div class="ws-input-wrap" :class="{ 'ws-invalid': errors.shiftName }">
            <input
              ref="shiftNameInput"
              v-model="formData.shiftName"
              type="text"
              class="ws-input"
              placeholder=""
              maxlength="50"
              @blur="validateField('shiftName')"
              @input="errors.shiftName = ''"
            />
            <span v-if="errors.shiftName" class="ws-field-error">{{ errors.shiftName }}</span>
          </div>
        </div>

        <!-- Giờ vào ca / Giờ hết ca -->
        <div class="ws-field-row ws-2col">
          <label class="ws-label ws-required">{{ t('workShift.fields.startTime') }}</label>
          <BaseTimePicker
            ref="startTimeRef"
            v-model="formData.startTime"
            :time-options="timeOptions"
            :error="!!errors.startTime"
            @blur="handleTimeBlur('startTime')"
            @select="(v) => selectTime('startTime', v)"
            @enter="handleTimeBlur('startTime')"
          />
          <label class="ws-label ws-required ws-label-right">{{ t('workShift.fields.endTime') }}</label>
          <BaseTimePicker
            ref="endTimeRef"
            v-model="formData.endTime"
            :time-options="timeOptions"
            :error="!!errors.endTime"
            @blur="handleTimeBlur('endTime')"
            @select="(v) => selectTime('endTime', v)"
            @enter="handleTimeBlur('endTime')"
          />
        </div>

        <!-- Bắt đầu nghỉ / Kết thúc nghỉ -->
        <div class="ws-field-row ws-2col">
          <label class="ws-label">{{ t('workShift.fields.breakStartTime') }}</label>
          <BaseTimePicker
            ref="breakStartRef"
            v-model="formData.breakStartTime"
            :time-options="timeOptions"
            :error="!!errors.breakRange"
            @blur="handleTimeBlur('breakStartTime')"
            @select="(v) => selectTime('breakStartTime', v)"
            @enter="handleTimeBlur('breakStartTime')"
          />
          <label class="ws-label ws-label-right">{{ t('workShift.fields.breakEndTime') }}</label>
          <BaseTimePicker
            ref="breakEndRef"
            v-model="formData.breakEndTime"
            :time-options="timeOptions"
            :error="!!errors.breakRange"
            @blur="handleTimeBlur('breakEndTime')"
            @select="(v) => selectTime('breakEndTime', v)"
            @enter="handleTimeBlur('breakEndTime')"
          />
        </div>

        <!-- Inline error cho khoảng nghỉ -->
        <div v-if="errors.breakRange" class="ws-field-row">
          <label class="ws-label"></label>
          <div style="color: #EF4444; font-size: 12px; line-height: 1.4;">{{ errors.breakRange }}</div>
        </div>

        <!-- Thời gian làm việc / Thời gian nghỉ (readonly) -->
        <div class="ws-field-row ws-2col">
          <label class="ws-label">{{ t('workShift.fields.workingHours') }}</label>
          <div class="ws-input-wrap">
            <input
              :value="formData.workingHours != null ? formData.workingHours : ''"
              type="text"
              class="ws-input ws-input-readonly"
              readonly
              tabindex="-1"
              placeholder=""
            />
          </div>

          <label class="ws-label ws-label-right">{{ t('workShift.fields.breakHours') }}</label>
          <div class="ws-input-wrap">
            <input
              :value="formData.breakHours != null ? formData.breakHours : ''"
              type="text"
              class="ws-input ws-input-readonly"
              readonly
              tabindex="-1"
              placeholder=""
            />
          </div>
        </div>

        <!-- Mô tả -->
        <div class="ws-field-row ws-align-top">
          <label class="ws-label" style="padding-top: 8px;">{{ t('workShift.fields.description') }}</label>
          <div class="ws-input-wrap">
            <textarea
              v-model="formData.description"
              class="ws-input ws-textarea"
              placeholder=""
              rows="3"
            ></textarea>
          </div>
        </div>

        <!-- Trạng thái (chỉ hiện khi sửa) -->
        <div v-if="isEdit" class="ws-field-row">
          <label class="ws-label">{{ t('workShift.fields.status') }}</label>
          <div class="ws-radio-group">
            <label class="ws-radio-label">
              <input type="radio" v-model="formData.status" :value="WorkShiftStatus.ACTIVE" />
              {{ t('workShift.status.active') }}
            </label>
            <label class="ws-radio-label">
              <input type="radio" v-model="formData.status" :value="WorkShiftStatus.INACTIVE" />
              {{ t('workShift.status.inactive') }}
            </label>
          </div>
        </div>
      </div>

      <!-- FOOTER -->
      <div class="ws-footer">
        <button class="ws-btn ws-btn-cancel" @click="handleClose">{{ t('common.cancel') }}</button>
        <button class="ws-btn ws-btn-save-add" @click="handleSaveAndAdd">{{ t('common.saveAndAdd') }}</button>
        <button class="ws-btn ws-btn-save" @click="handleSave">{{ t('common.save') }}</button>
      </div>
    </div>
  </div>

  <!-- CẢNH BÁO: lỗi validation (1 nút, focus về trường lỗi khi đóng) -->
  <MDialog
    :model-value="warnDialog.visible"
    type="warning"
    :title="t('common.warning')"
    :message="warnDialog.message"
    :confirm-text="t('common.close')"
    :hide-cancel="true"
    @update:model-value="(v) => (warnDialog.visible = v)"
    @confirm="closeWarnAndFocus"
  />

  <!-- Xác nhận đóng khi form có thay đổi chưa lưu -->
  <MDialog
    v-model="showConfirmClose"
    type="warning"
    :title="t('common.confirmClose')"
    :message="t('common.confirmCloseMessage')"
    :cancel-text="t('common.no')"
    :confirm-text="t('common.close')"
    @confirm="confirmClose"
  />
</template>

<script setup>
import { ref, watch, nextTick } from 'vue'
import { useTimePicker } from '@/composables/useTimePicker'
import { useDirtyForm } from '@/composables/useDirtyForm'
import { useI18n } from '@/locales/index.js'
import BaseTimePicker from '@/components/base/BaseTimePicker.vue'
import BaseTooltip from '@/components/base/BaseTooltip.vue'
import MDialog from '@/components/base/MDialog.vue'
import { WorkShiftStatus } from '@/constants/workShiftStatus'

const { t } = useI18n()

const props = defineProps({
  modelValue: Boolean,
  shiftData: Object,
})

const emit = defineEmits(['update:modelValue', 'save', 'saveAndAdd'])

const TIME_FIELDS = ['startTime', 'endTime', 'breakStartTime', 'breakEndTime']
const REQUIRED_FIELDS = ['shiftCode', 'shiftName', 'startTime', 'endTime']
const createDefaultErrors = () => ({ shiftCode: '', shiftName: '', startTime: '', endTime: '', breakRange: '' })

const isEdit = ref(false)
const warnDialog = ref({ visible: false, message: '' })

const defaultForm = () => ({
  shiftCode: '',
  shiftName: '',
  startTime: '',
  endTime: '',
  breakStartTime: '',
  breakEndTime: '',
  workingHours: null,
  breakHours: null,
  description: '',
  status: true, // WorkShiftStatus.ACTIVE
})

const formData = ref(defaultForm())
const errors = ref(createDefaultErrors())

// ===== Field refs cho focus về điểm lỗi =====
const firstInput     = ref(null) // shiftCode input (raw DOM)
const shiftNameInput = ref(null) // shiftName input (raw DOM)
const startTimeRef   = ref(null) // BaseTimePicker component (exposes .focus())
const endTimeRef     = ref(null)
const breakStartRef  = ref(null)
const breakEndRef    = ref(null)

/** Field nào đang giữ lỗi cuối cùng — focus sau khi user đóng warning dialog. */
const lastErrorField = ref(null)

/** Map tên field → ref tương ứng để gọi .focus(). */
const getFieldRef = (field) => ({
  shiftCode:      firstInput,
  shiftName:      shiftNameInput,
  startTime:      startTimeRef,
  endTime:        endTimeRef,
  breakStartTime: breakStartRef,
  breakEndTime:   breakEndRef,
}[field])

// ===== Time Picker (useTimePicker) =====
// Callback được gọi sau mỗi thay đổi giờ: validate required fields và tính lại giờ làm/nghỉ
const { timeOptions, selectTime, handleTimeBlur } = useTimePicker(
  formData,
  (field) => {
    if (field === 'startTime' || field === 'endTime') validateField(field)
    recalcAndValidate()
  }
)

// ===== Dirty Form (useDirtyForm) =====
const { showConfirmClose, snapshotForm, handleClose, confirmClose } = useDirtyForm(
  formData,
  () => emit('update:modelValue', false)
)

// ===== Watch open =====
/**
 * Khởi tạo form khi modal mở:
 * - Nếu có shiftData → điền dữ liệu chỉnh sửa (trim time string về "HH:mm").
 * - Nếu không → form trống để tạo mới.
 * Gọi snapshotForm() để useDirtyForm có baseline so sánh.
 */
watch(() => props.modelValue, (open) => {
  if (open) {
    if (props.shiftData) {
      isEdit.value = !!(props.shiftData?.id)
      const data = { ...props.shiftData }
      // Backend trả về "HH:mm:ss", trim về "HH:mm" cho time picker
      for (const f of TIME_FIELDS) {
        if (data[f] && data[f].length > 5) data[f] = data[f].substring(0, 5)
      }
      formData.value = { ...defaultForm(), ...data }
    } else {
      isEdit.value = false
      formData.value = defaultForm()
    }
    errors.value = createDefaultErrors()
    warnDialog.value.visible = false
    snapshotForm() // từ useDirtyForm — lưu baseline để detect dirty state

    nextTick(() => {
      if (firstInput.value) firstInput.value.focus()
    })
  }
})

// ===== Time helpers =====
/** Chuyển "HH:mm" thành tổng số phút từ 00:00. Trả null nếu chuỗi rỗng/undefined. */
const toMinutes = (t) => {
  if (!t) return null
  const [h, m] = t.split(':').map(Number)
  return h * 60 + (m || 0)
}

// ===== Recalc + validate break range =====
/** Tính lại giờ làm/nghỉ và validate khoảng nghỉ (không hiện dialog lỗi khi gõ dở). */
const recalcAndValidate = () => {
  recalcHours()
  validateBreakRange(false)
}

/**
 * Tính workingHours và breakHours từ formData và cập nhật trực tiếp vào formData.
 * Hỗ trợ ca đêm: nếu endTime < startTime thì cộng thêm 24×60 phút.
 * Break time cũng được ánh xạ tương tự để đảm bảo tính đúng khi ca vắt qua nửa đêm.
 */
const recalcHours = () => {
  const start = toMinutes(formData.value.startTime)
  const end = toMinutes(formData.value.endTime)
  const bStart = toMinutes(formData.value.breakStartTime)
  const bEnd = toMinutes(formData.value.breakEndTime)

  if (start === null || end === null) {
    formData.value.workingHours = null
    formData.value.breakHours = null
    return
  }

  // Tính giờ nghỉ; với ca đêm, ánh xạ breakStart/breakEnd vào không gian >0
  let breakMins = 0
  if (bStart !== null && bEnd !== null) {
    let mappedBStart = bStart
    let mappedBEnd = bEnd
    if (end < start) {
      // Ca đêm: thời gian thuộc phần "ngày hôm sau" (≤ end) cần cộng thêm 1440 phút
      if (bStart <= end) mappedBStart += 24 * 60
      if (bEnd <= end) mappedBEnd += 24 * 60
    }
    if (mappedBEnd > mappedBStart) {
      breakMins = mappedBEnd - mappedBStart
    }
  }
  formData.value.breakHours = Math.round((breakMins / 60) * 1000) / 1000

  // Tính giờ làm thực tế (trừ nghỉ); workMins âm = ca đêm → cộng 1440
  let workMins = end - start
  if (workMins < 0) workMins += 24 * 60
  formData.value.workingHours = Math.round((Math.max(0, workMins - breakMins) / 60) * 1000) / 1000
}

/**
 * Validate khoảng nghỉ giữa ca:
 * 1. Phải nhập đủ cả bắt đầu lẫn kết thúc (hoặc không nhập gì cả).
 * 2. Kết thúc nghỉ phải sau bắt đầu nghỉ.
 * 3. Khoảng nghỉ phải nằm trong khoảng giờ vào ca → giờ hết ca.
 *
 * @param {boolean} isSubmit - true = hiện warnDialog ngay cả khi chỉ 1 trong 2 trường có giá trị.
 * @returns {boolean} true nếu hợp lệ.
 */
const validateBreakRange = (isSubmit = false) => {
  const start = toMinutes(formData.value.startTime)
  const end = toMinutes(formData.value.endTime)
  const bStart = toMinutes(formData.value.breakStartTime)
  const bEnd = toMinutes(formData.value.breakEndTime)

  // Không nhập gì → hợp lệ
  if (bStart === null && bEnd === null) return true

  // Nhập 1 trong 2 → chỉ lỗi khi submit
  if (bStart === null || bEnd === null) {
    if (isSubmit) {
      const msg = t('workShift.validate.breakBothRequired')
      errors.value.breakRange = msg
      warnDialog.value = { visible: true, message: msg }
      lastErrorField.value = bStart === null ? 'breakStartTime' : 'breakEndTime'
    }
    return false
  }

  // Ánh xạ cho ca đêm
  let mappedEnd = end
  let mappedBStart = bStart
  let mappedBEnd = bEnd

  if (start !== null && end !== null && end < start) {
    mappedEnd += 24 * 60
    if (bStart <= end) mappedBStart += 24 * 60
    if (bEnd <= end) mappedBEnd += 24 * 60
  }

  if (mappedBEnd <= mappedBStart) {
    const msg = t('workShift.validate.breakEndAfterStart')
    errors.value.breakRange = msg
    if (isSubmit) {
      warnDialog.value = { visible: true, message: msg }
      lastErrorField.value = 'breakEndTime'
    }
    return false
  }

  if (start !== null && end !== null) {
    if (mappedBStart < start || mappedBEnd > mappedEnd) {
      const msg = t('workShift.validate.breakInRange')
      errors.value.breakRange = msg
      if (isSubmit) {
        warnDialog.value = { visible: true, message: msg }
        lastErrorField.value = 'breakStartTime'
      }
      return false
    }
  }

  errors.value.breakRange = ''
  return true
}

// ===== Validation =====
/** Validate 1 trường cụ thể và ghi lỗi vào errors[field]. */
const validateField = (field) => {
  if (field === 'shiftCode') {
    const v = formData.value.shiftCode?.trim()
    if (!v) errors.value.shiftCode = t('workShift.validate.shiftCodeRequired')
    else if (v.length > 20) errors.value.shiftCode = t('workShift.validate.shiftCodeMaxLength')
    else errors.value.shiftCode = ''
  }
  if (field === 'shiftName') {
    const v = formData.value.shiftName?.trim()
    if (!v) errors.value.shiftName = t('workShift.validate.shiftNameRequired')
    else if (v.length > 50) errors.value.shiftName = t('workShift.validate.shiftNameMaxLength')
    else errors.value.shiftName = ''
  }
  if (field === 'startTime') {
    errors.value.startTime = !formData.value.startTime ? t('workShift.validate.startTimeRequired') : ''
  }
  if (field === 'endTime') {
    errors.value.endTime = !formData.value.endTime ? t('workShift.validate.endTimeRequired') : ''
  }
}

/**
 * Validate toàn bộ form trước khi submit:
 * kiểm tra REQUIRED_FIELDS theo thứ tự, lỗi đầu tiên → hiện warning dialog + nhớ field,
 * sau đó validate khoảng nghỉ (cũng tự set warning + field nếu lỗi).
 */
const validateAll = () => {
  lastErrorField.value = null
  for (const f of REQUIRED_FIELDS) {
    validateField(f)
    if (errors.value[f]) {
      warnDialog.value = { visible: true, message: errors.value[f] }
      lastErrorField.value = f
      return false
    }
  }
  return validateBreakRange(true)
}

/**
 * Đóng warning dialog rồi focus về đúng input bị lỗi.
 * Với time picker còn mở luôn dropdown để user thấy ngay danh sách giờ.
 */
const closeWarnAndFocus = () => {
  warnDialog.value.visible = false
  const field = lastErrorField.value
  if (!field) return
  lastErrorField.value = null
  nextTick(() => {
    // focus() trên BaseTimePicker sẽ trigger @focus → tự mở dropdown
    getFieldRef(field)?.value?.focus()
  })
}

// ===== Save =====
/** Lưu ca làm việc: validate → tính lại giờ → emit 'save' để WorkShiftList xử lý. */
const handleSave = () => {
  if (!validateAll()) return
  recalcHours()
  emit('save', { ...formData.value })
}

/**
 * Lưu và tiếp tục thêm ca mới:
 * emit 'saveAndAdd' rồi reset form (giữ nguyên status để tiện thêm nhiều ca cùng loại).
 */
const handleSaveAndAdd = () => {
  if (!validateAll()) return
  recalcHours()
  emit('saveAndAdd', { ...formData.value })
  const status = formData.value.status
  formData.value = defaultForm()
  formData.value.status = status
  snapshotForm() // cập nhật baseline sau reset để useDirtyForm không báo dirty
  errors.value = createDefaultErrors()
}

// handleClose và confirmClose được cung cấp bởi useDirtyForm

// ===== Expose cho parent (WorkShiftList) set lỗi từ server =====
defineExpose({
  setFieldError(field, message) {
    if (field in errors.value) errors.value[field] = message
    warnDialog.value = { visible: true, message }
    lastErrorField.value = field
  },
})
</script>

<style scoped>
@import '@/assets/css/WorkShiftForm.css';
</style>
