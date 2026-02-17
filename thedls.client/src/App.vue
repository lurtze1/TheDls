<script setup lang="ts">
import { onMounted } from 'vue';
import { useAuth } from './composables/useAuth';
import NavBar from './components/NavBar.vue';

const { initialize, isLoading } = useAuth();

onMounted(() => {
  initialize();
});
</script>

<template>
  <div class="app-container">
    <NavBar />
    <main class="main-content">
      <div v-if="isLoading" class="loading-screen">
        Loading...
      </div>
      <router-view v-else />
    </main>
  </div>
</template>

<style scoped>
.app-container {
  min-height: 100vh;
  display: flex;
  flex-direction: column;
}

.main-content {
  flex: 1;
  padding: 1rem;
}

.loading-screen {
  display: flex;
  justify-content: center;
  align-items: center;
  min-height: 50vh;
  color: var(--color-text-light);
}
</style>
