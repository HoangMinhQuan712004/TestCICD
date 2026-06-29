<template>
  <div v-if="modelValue" class="modal-overlay" @click.self="$emit('update:modelValue', false)">
    <div class="modal-container" :style="{ width: width }">
      <div class="modal-header">
        <h2 class="modal-title">{{ title }}</h2>
        <div class="modal-close" @click="$emit('update:modelValue', false)">
          <i class="fas fa-times"></i>
        </div>
      </div>
      
      <div class="modal-body">
        <slot></slot>
      </div>

      <div class="modal-footer">
        <slot name="footer">
          <button class="btn-cancel" @click="$emit('update:modelValue', false)">Hủy bỏ</button>
          <button class="btn-save" @click="$emit('save')">Lưu</button>
        </slot>
      </div>
    </div>
  </div>
</template>

<script setup>
defineProps({
  modelValue: Boolean,
  title: String,
  width: { type: String, default: '800px' }
})
defineEmits(['update:modelValue', 'save'])
</script>
