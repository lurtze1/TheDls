<script setup lang="ts">
import { ref, onMounted } from 'vue';
import { useAppStatus } from '@/composables/useAppStatus';
import WordleScore from '@/components/WordleScore.vue';
import ScrandleScore from '@/components/ScrandleScore.vue';

const { status, fetchStatus } = useAppStatus();
const maintenanceDismissed = ref(false);

onMounted(() => {
  fetchStatus();
});
</script>

<template>
  <div class="play-view">
    <div
      v-if="status.maintenanceMode && !maintenanceDismissed"
      class="maintenance-banner"
    >
      <span>{{ status.maintenanceMessage || 'The site is in maintenance mode. Score submission is temporarily disabled.' }}</span>
      <button @click="maintenanceDismissed = true" class="dismiss-btn">&times;</button>
    </div>

    <h1>Submit Your Scores</h1>

    <div class="score-grid">
      <WordleScore class="score-card" />
      <ScrandleScore class="score-card" />
    </div>

    <div class="back-link">
      <router-link to="/">← Back to Leaderboard</router-link>
    </div>
  </div>
</template>

<style scoped>
.play-view {
  max-width: 900px;
  margin: 0 auto;
  padding: 1rem;
}

.play-view h1 {
  text-align: center;
  margin-bottom: 2rem;
}

.maintenance-banner {
  background: #fff3cd;
  border: 1px solid #ffc107;
  color: #856404;
  padding: 0.75rem 1rem;
  border-radius: 6px;
  margin-bottom: 1.5rem;
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 1rem;
}

.dismiss-btn {
  background: none;
  border: none;
  font-size: 1.25rem;
  cursor: pointer;
  color: inherit;
  padding: 0;
  line-height: 1;
}

.score-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(300px, 1fr));
  gap: 2rem;
}

.score-card {
  flex: 1;
}

.back-link {
  text-align: center;
  margin-top: 2rem;
}

.back-link a {
  color: var(--color-primary, #4a90d9);
  text-decoration: none;
}

.back-link a:hover {
  text-decoration: underline;
}
</style>
