<template>
  <div class="app-layout">
    <TheHeader />
    <div class="main-wrapper">
      <TheSidebar @toggle="handleSidebarToggle" />
      <main class="main-content" :class="{ 'collapsed-sidebar': isSidebarCollapsed }">
        <router-view />
      </main>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue'
import TheHeader from '@/layouts/TheHeader.vue'
import TheSidebar from '@/layouts/TheSidebar.vue'

const isSidebarCollapsed = ref(false)

const handleSidebarToggle = (collapsed) => {
  isSidebarCollapsed.value = collapsed
}
</script>

<style>
.main-wrapper {
  display: flex;
}
</style>
