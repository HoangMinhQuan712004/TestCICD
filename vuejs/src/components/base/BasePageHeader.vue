<template>
  <div class="bph">
    <h2 class="bph-title">{{ title }}</h2>
    <div class="bph-actions">
      <slot name="actions" />
    </div>
  </div>
</template>

<script setup>
defineProps({
  title: { type: String, default: '' },
})
</script>

<style scoped>
.bph {
  display: flex;
  align-items: center;
  justify-content: space-between;
  flex-shrink: 0;
}
.bph-title {
  font-size: 24px;
  font-family: Inter;
  font-weight: 700;
  color: #1f2937;
  margin: 0;
}
.bph-actions {
  display: flex;
  align-items: center;
  gap: 8px;
}
</style>
