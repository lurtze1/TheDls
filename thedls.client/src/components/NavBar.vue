<script setup lang="ts">
import { ref } from 'vue';
import { useAuth } from '@/composables/useAuth';

const { user, isAuthenticated, isAdmin, logout } = useAuth();
const showDropdown = ref(false);

function toggleDropdown() {
  showDropdown.value = !showDropdown.value;
}

function closeDropdown() {
  showDropdown.value = false;
}

async function handleLogout() {
  closeDropdown();
  await logout();
}
</script>

<template>
  <nav class="navbar">
    <div class="navbar-content">
      <router-link to="/" class="brand">TheDls</router-link>

      <div class="nav-links">
        <router-link to="/" class="nav-link">Leaderboard</router-link>
        <router-link v-if="isAuthenticated" to="/play" class="nav-link">Play</router-link>
        <router-link v-if="isAdmin" to="/admin" class="nav-link admin-link">Admin</router-link>
      </div>

      <div class="nav-right">
        <template v-if="isAuthenticated && user">
          <div class="user-menu" @click="toggleDropdown" v-click-outside="closeDropdown">
            <img
              v-if="user.profilePictureUrl"
              :src="user.profilePictureUrl"
              :alt="user.displayName"
              class="user-avatar"
            />
            <div v-else class="user-avatar-placeholder">
              {{ user.displayName.charAt(0).toUpperCase() }}
            </div>
            <span class="user-name">{{ user.displayName }}</span>
            <svg class="dropdown-arrow" width="12" height="12" viewBox="0 0 12 12">
              <path d="M3 5l3 3 3-3" stroke="currentColor" fill="none" stroke-width="2" />
            </svg>

            <div v-if="showDropdown" class="dropdown-menu">
              <div class="dropdown-header">
                <span class="dropdown-email">{{ user.email }}</span>
              </div>
              <hr class="dropdown-divider" />
              <button @click="handleLogout" class="dropdown-item">
                Sign out
              </button>
            </div>
          </div>
        </template>
        <template v-else>
          <router-link to="/login" class="login-btn">Sign in</router-link>
        </template>
      </div>
    </div>
  </nav>
</template>

<script lang="ts">
// Custom directive for click outside
export default {
  directives: {
    'click-outside': {
      mounted(el: HTMLElement & { _clickOutside?: (event: Event) => void }, binding: { value: () => void }) {
        el._clickOutside = (event: Event) => {
          if (!(el === event.target || el.contains(event.target as Node))) {
            binding.value();
          }
        };
        document.addEventListener('click', el._clickOutside);
      },
      unmounted(el: HTMLElement & { _clickOutside?: (event: Event) => void }) {
        if (el._clickOutside) {
          document.removeEventListener('click', el._clickOutside);
        }
      }
    }
  }
};
</script>

<style scoped>
.navbar {
  background: var(--color-background-soft);
  border-bottom: 1px solid var(--color-border);
  padding: 0 1rem;
  position: sticky;
  top: 0;
  z-index: 100;
}

.navbar-content {
  max-width: 1200px;
  margin: 0 auto;
  display: flex;
  align-items: center;
  justify-content: space-between;
  height: 60px;
}

.brand {
  font-size: 1.5rem;
  font-weight: bold;
  color: var(--color-text);
  text-decoration: none;
}

.nav-links {
  display: flex;
  gap: 1.5rem;
}

.nav-link {
  color: var(--color-text);
  text-decoration: none;
  font-weight: 500;
  padding: 0.5rem 0;
  border-bottom: 2px solid transparent;
  transition: border-color 0.2s;
}

.nav-link:hover,
.nav-link.router-link-active {
  border-bottom-color: var(--color-primary, #4a90d9);
}

.admin-link {
  color: #dc3545;
}

.nav-right {
  display: flex;
  align-items: center;
}

.login-btn {
  background: var(--color-primary, #4a90d9);
  color: white;
  padding: 0.5rem 1rem;
  border-radius: 6px;
  text-decoration: none;
  font-weight: 500;
  transition: background-color 0.2s;
}

.login-btn:hover {
  background: var(--color-primary-dark, #3a7bc8);
}

.user-menu {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  cursor: pointer;
  padding: 0.5rem;
  border-radius: 6px;
  position: relative;
  transition: background-color 0.2s;
}

.user-menu:hover {
  background: var(--color-background);
}

.user-avatar {
  width: 32px;
  height: 32px;
  border-radius: 50%;
  object-fit: cover;
}

.user-avatar-placeholder {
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

.user-name {
  font-weight: 500;
  max-width: 150px;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.dropdown-arrow {
  transition: transform 0.2s;
}

.user-menu:hover .dropdown-arrow {
  transform: translateY(2px);
}

.dropdown-menu {
  position: absolute;
  top: 100%;
  right: 0;
  margin-top: 0.5rem;
  background: var(--color-background);
  border: 1px solid var(--color-border);
  border-radius: 8px;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
  min-width: 200px;
  overflow: hidden;
}

.dropdown-header {
  padding: 0.75rem 1rem;
}

.dropdown-email {
  font-size: 0.875rem;
  color: var(--color-text-light);
}

.dropdown-divider {
  margin: 0;
  border: none;
  border-top: 1px solid var(--color-border);
}

.dropdown-item {
  display: block;
  width: 100%;
  padding: 0.75rem 1rem;
  background: none;
  border: none;
  text-align: left;
  cursor: pointer;
  font-size: 1rem;
  color: var(--color-text);
  transition: background-color 0.2s;
}

.dropdown-item:hover {
  background: var(--color-background-soft);
}

@media (max-width: 600px) {
  .user-name {
    display: none;
  }

  .nav-links {
    gap: 1rem;
  }
}
</style>
