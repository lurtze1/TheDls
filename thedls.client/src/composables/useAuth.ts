import { ref, computed, readonly } from 'vue';

export interface User {
  id: string;
  email: string;
  displayName: string;
  profilePictureUrl: string | null;
  isAdmin: boolean;
}

const user = ref<User | null>(null);
const isLoading = ref(true);
const isInitialized = ref(false);

export function useAuth() {
  const isAuthenticated = computed(() => user.value !== null);
  const isAdmin = computed(() => user.value?.isAdmin ?? false);

  async function checkAuthStatus(): Promise<boolean> {
    try {
      const response = await fetch('/api/auth/status');
      if (response.ok) {
        const data = await response.json();
        return data.isAuthenticated;
      }
      return false;
    } catch {
      return false;
    }
  }

  async function fetchUser(): Promise<User | null> {
    try {
      const response = await fetch('/api/auth/me');
      if (response.ok) {
        return await response.json();
      }
      return null;
    } catch {
      return null;
    }
  }

  async function initialize(): Promise<void> {
    if (isInitialized.value) return;

    isLoading.value = true;
    try {
      const authenticated = await checkAuthStatus();
      if (authenticated) {
        user.value = await fetchUser();
      } else {
        user.value = null;
      }
    } catch {
      user.value = null;
    } finally {
      isLoading.value = false;
      isInitialized.value = true;
    }
  }

  async function refreshUser(): Promise<void> {
    isLoading.value = true;
    try {
      user.value = await fetchUser();
    } catch {
      user.value = null;
    } finally {
      isLoading.value = false;
    }
  }

  function loginWithGoogle(returnUrl?: string): void {
    // Build absolute return URL so backend redirects back to frontend origin
    const absoluteReturnUrl = new URL(returnUrl || '/', window.location.origin).href;
    const url = `/api/auth/login/google?returnUrl=${encodeURIComponent(absoluteReturnUrl)}`;
    window.location.href = url;
  }

  async function logout(): Promise<void> {
    try {
      await fetch('/api/auth/logout', { method: 'POST' });
      user.value = null;
      window.location.href = '/';
    } catch (error) {
      console.error('Logout failed:', error);
    }
  }

  return {
    user: readonly(user),
    isAuthenticated,
    isAdmin,
    isLoading: readonly(isLoading),
    initialize,
    refreshUser,
    loginWithGoogle,
    logout
  };
}
