<template>
  <div id="toast-container">
    <transition-group name="toast-fade">
      <div v-for="toast in store.toasts" 
           :key="toast.id" 
           class="toast" 
           :class="`toast-${toast.type}`">
        <div class="toast-content">
          <i class="toast-icon fas" :class="getIcon(toast.type)"></i>
          <span class="toast-message">{{ toast.message }}</span>
        </div>
        <i class="fas fa-times toast-close" @click="store.remove(toast.id)"></i>
      </div>
    </transition-group>
  </div>
</template>

<script setup>
import { useToastStore } from '@/stores/toast'

const store = useToastStore()

const getIcon = (type) => {
  switch (type) {
    case 'success': return 'fa-check-circle'
    case 'error': return 'fa-exclamation-circle'
    case 'warning': return 'fa-exclamation-triangle'
    default: return 'fa-info-circle'
  }
}
</script>

<style scoped>
#toast-container {
  position: fixed;
  top: 24px;
  right: 24px;
  z-index: 10000;
  display: flex;
  flex-direction: column;
  gap: 12px;
  pointer-events: none;
}

.toast {
  pointer-events: auto;
  min-width: 320px;
  max-width: 450px;
  background: white;
  border-radius: 8px;
  box-shadow: 0 10px 15px -3px rgba(0, 0, 0, 0.1), 0 4px 6px -2px rgba(0, 0, 0, 0.05);
  padding: 16px;
  display: flex;
  align-items: center;
  justify-content: space-between;
  border-left: 4px solid #ccc;
  animation: slideIn 0.3s ease-out;
}

.toast-content {
  display: flex;
  align-items: center;
  gap: 12px;
}

.toast-icon {
  font-size: 20px;
}

.toast-message {
  font-size: 14px;
  font-weight: 500;
  color: #1F2937;
}

.toast-close {
  color: #9CA3AF;
  cursor: pointer;
  font-size: 14px;
  transition: color 0.2s;
}

.toast-close:hover {
  color: #4B5563;
}

/* Variants */
.toast-success { border-left-color: #10B981; }
.toast-success .toast-icon { color: #10B981; }

.toast-error { border-left-color: #EF4444; }
.toast-error .toast-icon { color: #EF4444; }

.toast-warning { border-left-color: #F59E0B; }
.toast-warning .toast-icon { color: #F59E0B; }

.toast-info { border-left-color: #3B82F6; }
.toast-info .toast-icon { color: #3B82F6; }

/* Transitions */
.toast-fade-enter-active,
.toast-fade-leave-active {
  transition: all 0.3s ease;
}
.toast-fade-enter-from {
  opacity: 0;
  transform: translateX(30px);
}
.toast-fade-leave-to {
  opacity: 0;
  transform: translateX(30px);
}

@keyframes slideIn {
  from {
    transform: translateX(100%);
    opacity: 0;
  }
  to {
    transform: translateX(0);
    opacity: 1;
  }
}
</style>
