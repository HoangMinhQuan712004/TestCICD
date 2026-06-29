<template>
  <div class="btp-wrap" :class="{ 'btp-invalid': error, 'btp-active': isOpen }">
    <input
      ref="inputRef"
      type="text"
      class="btp-input"
      placeholder="HH:MM"
      :value="modelValue"
      @input="handleInput"
      @focus="isOpen = true"
      @blur="scheduleClose"
      @keydown="filterKey"
      @keyup.enter="handleEnter"
    />
    <i class="far fa-clock btp-icon"></i>
    <!-- @mousedown.prevent giữ focus trên input khi click vào item dropdown -->
    <ul v-if="isOpen" class="btp-dropdown" @mousedown.prevent>
      <li
        v-for="time in timeOptions"
        :key="time"
        :class="{ 'btp-selected': modelValue === time }"
        @click="handleSelect(time)"
      >
        {{ time }}
      </li>
    </ul>
  </div>
</template>

<script setup>
import { ref, onBeforeUnmount } from 'vue'

defineProps({
  modelValue:  { type: String,  default: '' },
  timeOptions: { type: Array,   default: () => [] },
  error:       { type: Boolean, default: false },
})

const emit = defineEmits(['update:modelValue', 'blur', 'select', 'enter'])

const inputRef = ref(null)
const isOpen   = ref(false)

// Delay 150ms để click trên item kịp fire trước khi dropdown đóng
let closeTimer = null
const scheduleClose = () => {
  closeTimer = setTimeout(() => {
    isOpen.value = false
    emit('blur')
  }, 150)
}
onBeforeUnmount(() => clearTimeout(closeTimer))

const handleSelect = (time) => {
  emit('update:modelValue', time)
  emit('select', time)
  isOpen.value = false
}

const handleEnter = () => {
  isOpen.value = false
  emit('enter')
}

// Lọc ký tự không hợp lệ sau mỗi input (bao gồm paste)
const handleInput = (e) => {
  const filtered = e.target.value.replace(/[^\d:]/g, '')
  if (filtered !== e.target.value) e.target.value = filtered
  emit('update:modelValue', filtered)
}

// Chặn phím chữ ngay từ keydown — chỉ block ký tự in được (length===1) không phải số/':'
const filterKey = (e) => {
  if (e.key.length === 1 && !/[\d:]/.test(e.key) && !e.ctrlKey && !e.metaKey && !e.altKey) {
    e.preventDefault()
  }
}

defineExpose({ focus: () => inputRef.value?.focus() })
</script>

<style scoped>
.btp-wrap {
  position: relative;
  display: flex;
  flex-direction: column;
  z-index: 1;
}

.btp-active { z-index: 100; }

.btp-input {
  width: 100%;
  height: 32px;
  padding: 0 30px 0 10px;
  border: 1px solid #d1d5db;
  border-radius: 4px;
  font-size: 13px;
  color: #1f2937;
  background: #fff;
  outline: none;
  cursor: text;
  font-family: inherit;
  box-sizing: border-box;
  transition: border-color 0.15s;
}

.btp-input::placeholder { color: #9ca3af; }

.btp-input:focus {
  border-color: #00b594;
  box-shadow: 0 0 0 2px rgba(0, 181, 148, 0.15);
}

.btp-invalid .btp-input { border-color: #ef4444; }
.btp-invalid .btp-input:focus { box-shadow: 0 0 0 2px rgba(239, 68, 68, 0.15); }

.btp-icon {
  position: absolute;
  right: 10px;
  top: 16px;
  transform: translateY(-50%);
  color: #6b7280;
  pointer-events: none;
  font-size: 14px;
}

.btp-dropdown {
  position: absolute;
  top: 34px;
  left: 0;
  width: 100%;
  max-height: 160px;
  overflow-y: auto;
  background: #fff;
  border: 1px solid #d1d5db;
  border-radius: 4px;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
  z-index: 1000;
  padding: 4px 0;
  list-style: none;
  margin: 0;
}

.btp-dropdown li {
  padding: 6px 12px;
  margin: 0 4px;
  border-radius: 4px;
  font-size: 13px;
  color: #1f2937;
  cursor: pointer;
  text-align: center;
}

.btp-dropdown li:hover { background: #e8faf6; color: #00b594; }
.btp-dropdown .btp-selected { background: #00b594; color: #fff; }
</style>
