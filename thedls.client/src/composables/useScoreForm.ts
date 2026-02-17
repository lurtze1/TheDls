import { ref } from 'vue';
import { useScoreTracking } from './useScoreTracking';

export interface ScoreFormState {
  pastedResult: string;
  showFields: boolean;
}

export function useScoreForm() {
  const { fetchingData, sendingData, completed, fetchScore, postScore } = useScoreTracking();
  const pastedResult = ref('');

  function handlePaste(event: ClipboardEvent) {
    event.preventDefault();
    const pastedText = event.clipboardData?.getData('text');
    if (pastedText) {
      pastedResult.value = pastedText;
    }
  }

  function clearPastedResult() {
    pastedResult.value = '';
  }

  return {
    fetchingData,
    sendingData,
    completed,
    fetchScore,
    postScore,
    pastedResult,
    handlePaste,
    clearPastedResult
  };
}
