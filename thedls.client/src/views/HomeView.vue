<script setup lang="ts">
import { ref, onMounted } from 'vue';
import { useAuth } from '@/composables/useAuth';
import ScoreGridDisplay from '@/components/base/ScoreGridDisplay.vue';

interface LeaderboardEntry {
  id: string;
  userId: string;
  userDisplayName: string;
  userProfilePicture: string | null;
  attempts?: number;
  attemptsGrid?: string;
  score?: number;
  resultGrid?: string;
  timeAchieved: string;
  enjoyed: boolean;
  beatable: boolean;
}

const { isAuthenticated } = useAuth();

const wordleScores = ref<LeaderboardEntry[]>([]);
const scrandleScores = ref<LeaderboardEntry[]>([]);
const isLoading = ref(true);
const error = ref<string | null>(null);

async function fetchLeaderboards() {
  isLoading.value = true;
  error.value = null;

  try {
    const [wordleRes, scrandleRes] = await Promise.all([
      fetch('/api/leaderboard/wordle'),
      fetch('/api/leaderboard/scrandle')
    ]);

    if (wordleRes.ok) {
      wordleScores.value = await wordleRes.json();
    }

    if (scrandleRes.ok) {
      scrandleScores.value = await scrandleRes.json();
    }
  } catch (e) {
    error.value = 'Failed to load leaderboards';
    console.error(e);
  } finally {
    isLoading.value = false;
  }
}

onMounted(() => {
  fetchLeaderboards();
});
</script>

<template>
  <div class="home-view">
    <div class="hero">
      <h1>TheDls Leaderboard</h1>
      <p class="subtitle">Today's word game scores</p>
      <router-link v-if="!isAuthenticated" to="/login" class="cta-btn">
        Sign in to submit your score
      </router-link>
      <router-link v-else to="/play" class="cta-btn">
        Submit your score
      </router-link>
    </div>

    <div v-if="isLoading" class="loading">
      Loading leaderboards...
    </div>

    <div v-else-if="error" class="error">
      {{ error }}
    </div>

    <div v-else class="leaderboards">
      <section class="leaderboard-section">
        <h2>Wordle</h2>
        <div v-if="wordleScores.length === 0" class="empty">
          No scores submitted today yet.
        </div>
        <div v-else class="leaderboard-list">
          <div
            v-for="(entry, index) in wordleScores"
            :key="entry.id"
            class="leaderboard-entry"
          >
            <div class="rank">{{ index + 1 }}</div>
            <div class="user-info">
              <img
                v-if="entry.userProfilePicture"
                :src="entry.userProfilePicture"
                :alt="entry.userDisplayName"
                class="avatar"
              />
              <div v-else class="avatar-placeholder">
                {{ entry.userDisplayName.charAt(0).toUpperCase() }}
              </div>
              <span class="username">{{ entry.userDisplayName }}</span>
            </div>
            <div class="score-info">
              <span class="score-value">{{ entry.attempts }}/6</span>
              <ScoreGridDisplay
                v-if="entry.attemptsGrid"
                :grid="entry.attemptsGrid"
                format="wordle"
                class="mini-grid"
              />
            </div>
          </div>
        </div>
      </section>

      <section class="leaderboard-section">
        <h2>Scrandle</h2>
        <div v-if="scrandleScores.length === 0" class="empty">
          No scores submitted today yet.
        </div>
        <div v-else class="leaderboard-list">
          <div
            v-for="(entry, index) in scrandleScores"
            :key="entry.id"
            class="leaderboard-entry"
          >
            <div class="rank">{{ index + 1 }}</div>
            <div class="user-info">
              <img
                v-if="entry.userProfilePicture"
                :src="entry.userProfilePicture"
                :alt="entry.userDisplayName"
                class="avatar"
              />
              <div v-else class="avatar-placeholder">
                {{ entry.userDisplayName.charAt(0).toUpperCase() }}
              </div>
              <span class="username">{{ entry.userDisplayName }}</span>
            </div>
            <div class="score-info">
              <span class="score-value">{{ entry.score }}/10</span>
              <ScoreGridDisplay
                v-if="entry.resultGrid"
                :grid="entry.resultGrid"
                format="scrandle"
                class="mini-grid"
              />
            </div>
          </div>
        </div>
      </section>
    </div>
  </div>
</template>

<style scoped>
.home-view {
  max-width: 900px;
  margin: 0 auto;
  padding: 1rem;
}

.hero {
  text-align: center;
  padding: 2rem 0;
}

.hero h1 {
  margin: 0 0 0.5rem 0;
  font-size: 2rem;
}

.subtitle {
  color: var(--color-text-light);
  margin: 0 0 1.5rem 0;
}

.cta-btn {
  display: inline-block;
  background: var(--color-primary, #4a90d9);
  color: white;
  padding: 0.75rem 1.5rem;
  border-radius: 6px;
  text-decoration: none;
  font-weight: 500;
  transition: background-color 0.2s;
}

.cta-btn:hover {
  background: var(--color-primary-dark, #3a7bc8);
}

.loading,
.error,
.empty {
  text-align: center;
  padding: 2rem;
  color: var(--color-text-light);
}

.error {
  color: var(--color-error, #dc3545);
}

.leaderboards {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(300px, 1fr));
  gap: 2rem;
  margin-top: 2rem;
}

.leaderboard-section {
  background: var(--color-background-soft);
  border: 1px solid var(--color-border);
  border-radius: 12px;
  padding: 1.5rem;
}

.leaderboard-section h2 {
  margin: 0 0 1rem 0;
  font-size: 1.25rem;
  text-align: center;
}

.leaderboard-list {
  display: flex;
  flex-direction: column;
  gap: 0.75rem;
}

.leaderboard-entry {
  display: flex;
  align-items: center;
  gap: 1rem;
  padding: 0.75rem;
  background: var(--color-background);
  border-radius: 8px;
}

.rank {
  font-size: 1.25rem;
  font-weight: bold;
  color: var(--color-text-light);
  min-width: 2rem;
  text-align: center;
}

.user-info {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  flex: 1;
  min-width: 0;
}

.avatar {
  width: 32px;
  height: 32px;
  border-radius: 50%;
  object-fit: cover;
}

.avatar-placeholder {
  width: 32px;
  height: 32px;
  border-radius: 50%;
  background: var(--color-primary, #4a90d9);
  color: white;
  display: flex;
  align-items: center;
  justify-content: center;
  font-weight: bold;
  font-size: 0.875rem;
}

.username {
  font-weight: 500;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.score-info {
  display: flex;
  flex-direction: column;
  align-items: flex-end;
  gap: 0.25rem;
}

.score-value {
  font-weight: bold;
  font-size: 1.1rem;
}

.mini-grid {
  font-size: 0.5rem;
  line-height: 1;
}
</style>
