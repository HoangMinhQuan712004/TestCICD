<template>
  <div class="form-group" :class="{ 'invalid': error }">
    <div v-if="label" class="label-row">
      <label>{{ label }} <span v-if="required" class="required">*</span></label>
      <slot name="label-right"></slot>
    </div>
    <div class="input-wrapper">
      <input 
        v-if="type !== 'textarea'"
        :type="type" 
        :value="modelValue" 
        @input="$emit('update:modelValue', $event.target.value)"
        class="form-control"
        :placeholder="placeholder"
        v-bind="$attrs"
      >
      <textarea
        v-else
        :value="modelValue"
        @input="$emit('update:modelValue', $event.target.value)"
        class="form-control"
        :placeholder="placeholder"
        v-bind="$attrs"
      ></textarea>
      
      <div v-if="$slots.suffix || hasAction" class="input-suffix">
        <slot name="suffix">
          <i v-if="actionIcon === 'plus'" class="fas fa-plus color-primary action-icon" @click="$emit('action')"></i>
          <i v-if="actionIcon === 'dots'" class="fas fa-ellipsis-h action-icon" @click="$emit('action')"></i>
        </slot>
      </div>
    </div>
    <div v-if="error" class="error-message">{{ errorMessage }}</div>
  </div>
</template>

<script setup>
defineProps({
  modelValue: [String, Number],
  label: String,
  type: { type: String, default: 'text' },
  required: Boolean,
  error: Boolean,
  errorMessage: String,
  placeholder: String,
  hasAction: Boolean,
  actionIcon: { type: String, default: 'plus' } // plus, dots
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

.label-row {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.label-row label {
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
  padding: 8px 12px;
  border: 1px solid #D1D5DB;
  border-radius: 4px;
  font-size: 14px;
  outline: none;
  transition: border-color 0.2s;
}

textarea.form-control {
  height: auto;
  min-height: 80px;
}

.form-control:focus {
  border-color: #3B82F6;
}

.input-suffix {
  position: absolute;
  right: 12px;
  display: flex;
  gap: 8px;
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
