import { ref, readonly } from 'vue';

export interface AppStatus {
  maintenanceMode: boolean;
  maintenanceMessage: string | null;
}

const status = ref<AppStatus>({
  maintenanceMode: false,
  maintenanceMessage: null
});
const isLoading = ref(false);

export function useAppStatus() {
  async function fetchStatus(): Promise<void> {
    isLoading.value = true;
    try {
      const response = await fetch('/api/leaderboard/status');
      if (response.ok) {
        const data = await response.json();
        status.value = {
          maintenanceMode: data.maintenanceMode,
          maintenanceMessage: data.maintenanceMessage
        };
      }
    } catch (error) {
      console.error('Failed to fetch app status:', error);
    } finally {
      isLoading.value = false;
    }
  }

  return {
    status: readonly(status),
    isLoading: readonly(isLoading),
    fetchStatus
  };
}
