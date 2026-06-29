<template>
  <div class="form-group" :class="{ 'invalid': error }">
    <label v-if="label">{{ label }} <span v-if="required" class="required">*</span></label>
    <div class="input-wrapper">
      <select 
        :value="modelValue" 
        @change="$emit('update:modelValue', $event.target.value)"
        class="form-control"
        v-bind="$attrs"
      >
        <option v-if="placeholder" value="" disabled selected>{{ placeholder }}</option>
        <option v-for="opt in options" :key="opt.value || opt" :value="opt.value || opt">
          {{ opt.label || opt }}
        </option>
      </select>
      
      <div v-if="hasAction" class="input-suffix">
        <i v-if="actionIcon === 'plus'" class="fas fa-plus color-primary action-icon" @click="$emit('action')"></i>
        <i v-if="actionIcon === 'dots'" class="fas fa-ellipsis-h action-icon" @click="$emit('action')"></i>
      </div>
    </div>
    <div v-if="error" class="error-message">{{ errorMessage }}</div>
  </div>
</template>

<script setup>
defineProps({
  modelValue: [String, Number],
  label: String,
  options: { type: Array, default: () => [] },
  required: Boolean,
  error: Boolean,
  errorMessage: String,
  placeholder: String,
  hasAction: Boolean,
  actionIcon: { type: String, default: 'plus' }
})

defineEmits(['update:modelValue', 'action'])
</script>

<style scoped>
.form-group {
  margin-bottom: 12px;
  display: flex;
  flex-direction: column;
  gap: 4px;
}

label {
  font-size: 13px;
  font-weight: 600;
  color: #374151;
}

.required {
  color: #EF4444;
  margin-left: 2px;
}

.input-wrapper {
  position: relative;
  display: flex;
  align-items: center;
}

.form-control {
  width: 100%;
  height: 36px;
  padding: 0 30px 0 12px; /* Extra padding for dropdown arrow and suffix icon */
  border: 1px solid #D1D5DB;
  border-radius: 4px;
  font-size: 14px;
  outline: none;
  background: #fff;
  cursor: pointer;
  appearance: none;
  background-image: url("data:image/svg+xml,%3csvg xmlns='http://www.w3.org/2000/svg' fill='none' viewBox='0 0 20 20'%3e%3cpath stroke='%236b7280' stroke-linecap='round' stroke-linejoin='round' stroke-width='1.5' d='M6 8l4 4 4-4'/%3e%3c/svg%3e");
  background-repeat: no-repeat;
  background-position: right 8px center;
  background-size: 20px;
}

.form-control:focus {
  border-color: #3B82F6;
}

.input-suffix {
  position: absolute;
  right: 32px; /* Positioned before the dropdown arrow */
  display: flex;
  align-items: center;
}

.action-icon {
  cursor: pointer;
  color: #9CA3AF;
  font-size: 14px;
}

.action-icon.color-primary {
  color: #3B82F6;
}

.invalid .form-control {
  border-color: #EF4444;
}

.error-message {
  color: #EF4444;
  font-size: 12px;
}
</style>
