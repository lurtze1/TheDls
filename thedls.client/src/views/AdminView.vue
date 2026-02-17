<script setup lang="ts">
import { ref, onMounted, computed } from 'vue';

interface User {
  id: string;
  email: string;
  displayName: string;
  profilePictureUrl: string | null;
}

interface Score {
  id: string;
  type: string;
  userId: string;
  userDisplayName: string;
  timeAchieved: string;
  attempts?: number;
  attemptsGrid?: string;
  score?: number;
  resultGrid?: string;
}

const maintenanceMode = ref(false);
const maintenanceMessage = ref('');
const users = ref<User[]>([]);
const wordleScores = ref<Score[]>([]);
const scrandleScores = ref<Score[]>([]);
const selectedDate = ref(new Date().toISOString().split('T')[0]);
const isLoading = ref(true);
const isSaving = ref(false);
const message = ref<{ type: 'success' | 'error'; text: string } | null>(null);

const allScores = computed(() => [
  ...wordleScores.value.map(s => ({ ...s, type: 'wordle' })),
  ...scrandleScores.value.map(s => ({ ...s, type: 'scrandle' }))
]);

async function fetchMaintenanceStatus() {
  try {
    const response = await fetch('/api/admin/maintenance');
    if (response.ok) {
      const data = await response.json();
      maintenanceMode.value = data.maintenanceMode;
      maintenanceMessage.value = data.message || '';
    }
  } catch (error) {
    console.error('Failed to fetch maintenance status:', error);
  }
}

async function toggleMaintenance() {
  isSaving.value = true;
  try {
    const response = await fetch('/api/admin/maintenance', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({
        enabled: !maintenanceMode.value,
        message: maintenanceMessage.value || null
      })
    });

    if (response.ok) {
      const data = await response.json();
      maintenanceMode.value = data.maintenanceMode;
      showMessage('success', `Maintenance mode ${maintenanceMode.value ? 'enabled' : 'disabled'}`);
    } else {
      showMessage('error', 'Failed to update maintenance mode');
    }
  } catch (error) {
    showMessage('error', 'Failed to update maintenance mode');
  } finally {
    isSaving.value = false;
  }
}

async function fetchUsers() {
  try {
    const response = await fetch('/api/admin/users');
    if (response.ok) {
      users.value = await response.json();
    }
  } catch (error) {
    console.error('Failed to fetch users:', error);
  }
}

async function fetchScoresForDate() {
  isLoading.value = true;
  try {
    const response = await fetch(`/api/admin/scores/${selectedDate.value}`);
    if (response.ok) {
      const data = await response.json();
      wordleScores.value = data.wordleScores || [];
      scrandleScores.value = data.scrandleScores || [];
    }
  } catch (error) {
    console.error('Failed to fetch scores:', error);
  } finally {
    isLoading.value = false;
  }
}

async function deleteScore(score: Score) {
  if (!confirm(`Delete ${score.type} score for ${score.userDisplayName}?`)) {
    return;
  }

  try {
    const response = await fetch(`/api/admin/scores/${score.type}/${score.id}`, {
      method: 'DELETE'
    });

    if (response.ok) {
      showMessage('success', 'Score deleted');
      fetchScoresForDate();
    } else {
      showMessage('error', 'Failed to delete score');
    }
  } catch (error) {
    showMessage('error', 'Failed to delete score');
  }
}

function showMessage(type: 'success' | 'error', text: string) {
  message.value = { type, text };
  setTimeout(() => {
    message.value = null;
  }, 3000);
}

onMounted(() => {
  Promise.all([
    fetchMaintenanceStatus(),
    fetchUsers(),
    fetchScoresForDate()
  ]);
});
</script>

<template>
  <div class="admin-view">
    <h1>Admin Dashboard</h1>

    <div v-if="message" :class="['message', message.type]">
      {{ message.text }}
    </div>

    <section class="admin-section">
      <h2>Maintenance Mode</h2>
      <div class="maintenance-controls">
        <div class="form-group">
          <label for="maintenance-message">Maintenance Message (optional)</label>
          <input
            id="maintenance-message"
            v-model="maintenanceMessage"
            type="text"
            placeholder="Enter a message to show users..."
          />
        </div>
        <button
          @click="toggleMaintenance"
          :disabled="isSaving"
          :class="['toggle-btn', maintenanceMode ? 'active' : '']"
        >
          {{ maintenanceMode ? 'Disable Maintenance Mode' : 'Enable Maintenance Mode' }}
        </button>
        <p v-if="maintenanceMode" class="status-text warning">
          Maintenance mode is currently ENABLED
        </p>
        <p v-else class="status-text">
          Maintenance mode is currently disabled
        </p>
      </div>
    </section>

    <section class="admin-section">
      <h2>Manage Scores</h2>
      <div class="date-picker">
        <label for="score-date">Select Date:</label>
        <input
          id="score-date"
          v-model="selectedDate"
          type="date"
          @change="fetchScoresForDate"
        />
      </div>

      <div v-if="isLoading" class="loading">Loading scores...</div>

      <div v-else-if="allScores.length === 0" class="empty">
        No scores for this date.
      </div>

      <table v-else class="scores-table">
        <thead>
          <tr>
            <th>User</th>
            <th>Game</th>
            <th>Score</th>
            <th>Time</th>
            <th>Actions</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="score in allScores" :key="score.id">
            <td>{{ score.userDisplayName }}</td>
            <td>{{ score.type }}</td>
            <td>
              <template v-if="score.type === 'wordle'">
                {{ score.attempts }}/6
              </template>
              <template v-else>
                {{ score.score }}/10
              </template>
            </td>
            <td>{{ new Date(score.timeAchieved).toLocaleTimeString() }}</td>
            <td>
              <button @click="deleteScore(score)" class="delete-btn">
                Delete
              </button>
            </td>
          </tr>
        </tbody>
      </table>
    </section>

    <section class="admin-section">
      <h2>Users ({{ users.length }})</h2>
      <div v-if="users.length === 0" class="empty">No users found.</div>
      <div v-else class="users-list">
        <div v-for="user in users" :key="user.id" class="user-item">
          <img
            v-if="user.profilePictureUrl"
            :src="user.profilePictureUrl"
            :alt="user.displayName"
            class="avatar"
          />
          <div v-else class="avatar-placeholder">
            {{ user.displayName.charAt(0).toUpperCase() }}
          </div>
          <div class="user-details">
            <span class="user-name">{{ user.displayName }}</span>
            <span class="user-email">{{ user.email }}</span>
          </div>
        </div>
      </div>
    </section>

    <div class="back-link">
      <router-link to="/">← Back to Leaderboard</router-link>
    </div>
  </div>
</template>

<style scoped>
.admin-view {
  max-width: 900px;
  margin: 0 auto;
  padding: 1rem;
}

.admin-view h1 {
  text-align: center;
  margin-bottom: 2rem;
}

.message {
  padding: 0.75rem 1rem;
  border-radius: 6px;
  margin-bottom: 1rem;
  text-align: center;
}

.message.success {
  background: #d4edda;
  color: #155724;
  border: 1px solid #c3e6cb;
}

.message.error {
  background: #f8d7da;
  color: #721c24;
  border: 1px solid #f5c6cb;
}

.admin-section {
  background: var(--color-background-soft);
  border: 1px solid var(--color-border);
  border-radius: 12px;
  padding: 1.5rem;
  margin-bottom: 2rem;
}

.admin-section h2 {
  margin: 0 0 1rem 0;
  font-size: 1.25rem;
}

.maintenance-controls {
  display: flex;
  flex-direction: column;
  gap: 1rem;
}

.form-group {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
}

.form-group label {
  font-weight: 500;
}

.form-group input {
  padding: 0.5rem;
  border: 1px solid var(--color-border);
  border-radius: 4px;
  font-size: 1rem;
}

.toggle-btn {
  padding: 0.75rem 1.5rem;
  border: none;
  border-radius: 6px;
  font-size: 1rem;
  cursor: pointer;
  background: var(--color-primary, #4a90d9);
  color: white;
  transition: background-color 0.2s;
}

.toggle-btn:hover {
  background: var(--color-primary-dark, #3a7bc8);
}

.toggle-btn.active {
  background: #dc3545;
}

.toggle-btn.active:hover {
  background: #c82333;
}

.toggle-btn:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.status-text {
  margin: 0;
  font-size: 0.875rem;
  color: var(--color-text-light);
}

.status-text.warning {
  color: #dc3545;
  font-weight: 500;
}

.date-picker {
  display: flex;
  align-items: center;
  gap: 1rem;
  margin-bottom: 1rem;
}

.date-picker input {
  padding: 0.5rem;
  border: 1px solid var(--color-border);
  border-radius: 4px;
  font-size: 1rem;
}

.loading,
.empty {
  text-align: center;
  padding: 1rem;
  color: var(--color-text-light);
}

.scores-table {
  width: 100%;
  border-collapse: collapse;
}

.scores-table th,
.scores-table td {
  padding: 0.75rem;
  text-align: left;
  border-bottom: 1px solid var(--color-border);
}

.scores-table th {
  font-weight: 600;
  background: var(--color-background);
}

.delete-btn {
  background: #dc3545;
  color: white;
  border: none;
  padding: 0.375rem 0.75rem;
  border-radius: 4px;
  cursor: pointer;
  font-size: 0.875rem;
}

.delete-btn:hover {
  background: #c82333;
}

.users-list {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(250px, 1fr));
  gap: 1rem;
}

.user-item {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  padding: 0.75rem;
  background: var(--color-background);
  border-radius: 8px;
}

.avatar {
  width: 40px;
  height: 40px;
  border-radius: 50%;
  object-fit: cover;
}

.avatar-placeholder {
  width: 40px;
  height: 40px;
  border-radius: 50%;
  background: var(--color-primary, #4a90d9);
  color: white;
  display: flex;
  align-items: center;
  justify-content: center;
  font-weight: bold;
}

.user-details {
  display: flex;
  flex-direction: column;
  min-width: 0;
}

.user-name {
  font-weight: 500;
}

.user-email {
  font-size: 0.875rem;
  color: var(--color-text-light);
  overflow: hidden;
  text-overflow: ellipsis;
}

.back-link {
  text-align: center;
  margin-top: 1rem;
}

.back-link a {
  color: var(--color-primary, #4a90d9);
  text-decoration: none;
}

.back-link a:hover {
  text-decoration: underline;
}
</style>
