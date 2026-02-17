import { ref } from 'vue';

export interface ScoreData {
  enjoyed: boolean;
  beatable: boolean;
}

export interface PostScoreResult {
  success: boolean;
  error?: 'unauthorized' | 'maintenance' | 'conflict' | 'unknown';
  message?: string;
}

export function useScoreTracking() {
  const fetchingData = ref(false);
  const sendingData = ref(false);
  const completed = ref(false);
  const error = ref<string | null>(null);

  async function fetchScore(endpoint: string) {
    fetchingData.value = true;
    error.value = null;
    try {
      const response = await fetch(endpoint);
      fetchingData.value = false;

      if (response.ok) {
        const data = await response.json();
        completed.value = true;
        return data;
      }

      if (response.status === 401) {
        error.value = 'Please sign in to view your score';
      }

      return null;
    } catch (err) {
      fetchingData.value = false;
      console.error('Error fetching score:', err);
      error.value = 'Failed to fetch score';
      return null;
    }
  }

  async function postScore(endpoint: string, scoreData: object): Promise<PostScoreResult> {
    sendingData.value = true;
    error.value = null;
    try {
      const response = await fetch(endpoint, {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
        },
        body: JSON.stringify(scoreData)
      });

      sendingData.value = false;

      if (response.ok) {
        return { success: true };
      }

      if (response.status === 401) {
        error.value = 'Please sign in to submit your score';
        return { success: false, error: 'unauthorized', message: 'Please sign in to submit your score' };
      }

      if (response.status === 503) {
        error.value = 'The site is in maintenance mode';
        return { success: false, error: 'maintenance', message: 'The site is in maintenance mode' };
      }

      if (response.status === 409) {
        const data = await response.json().catch(() => ({}));
        error.value = data.message || 'You have already submitted a score today';
        return { success: false, error: 'conflict', message: error.value ?? undefined };
      }

      return { success: false, error: 'unknown' };
    } catch (err) {
      sendingData.value = false;
      console.error('Error posting score:', err);
      error.value = 'Failed to submit score';
      return { success: false, error: 'unknown', message: 'Failed to submit score' };
    }
  }

  return {
    fetchingData,
    sendingData,
    completed,
    error,
    fetchScore,
    postScore
  };
}
