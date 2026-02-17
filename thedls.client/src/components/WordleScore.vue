<template>
  <div class="score-card wordle-score">
    <h1>Wordle Score</h1>

    <div v-if="fetchingData" class="loading">
      Loading...
    </div>
    <div v-if="completed" class="content">
      <score-display-field label="Attempts:" :value="`${todaysScore.attempts}/6`" />
      <score-checkbox-field v-model="todaysScore.enjoyed"
                            label="Was it enjoyable?"
                            readonly />
      <score-checkbox-field v-model="todaysScore.beatable"
                            label="Did it feel beatable?"
                            readonly />
      <score-grid-display v-if="todaysScore.attemptsGrid"
                          :grid="todaysScore.attemptsGrid"
                          format="wordle" />
    </div>
    <score-input-section v-if="!completed"
                         :enjoyed="todaysScore.enjoyed"
                         :beatable="todaysScore.beatable"
                         :show-fields="todaysScore.attempts > 0"
                         @update:enjoyed="todaysScore.enjoyed = $event"
                         @update:beatable="todaysScore.beatable = $event">
      <template #paste>
        <div>
          <label>Paste your Wordle result:</label>
          <textarea v-model="pastedResult"
                    @paste="handlePaste"
                    placeholder="Paste your Wordle result here (e.g., Wordle 1,678 5/6)">
          </textarea>
          <button v-if="pastedResult" @click="parseWordle">Parse Result</button>
        </div>
      </template>

      <template #fields>
        <score-display-field label="Attempts:" :value="`${todaysScore.attempts}/6`" />
        <score-grid-display v-if="todaysScore.attemptsGrid"
                            :grid="todaysScore.attemptsGrid"
                            format="wordle" />
      </template>

      <template #submit>
        <button @click="submitWordleScore" class="submit-btn">Submit</button>
      </template>
    </score-input-section>
  </div>
</template>

<script lang="ts">
  import { defineComponent } from 'vue';
  import { useScoreTracking } from '../composables/useScoreTracking';
  import ScoreInputSection from './base/ScoreInputSection.vue';
  import ScoreDisplayField from './base/ScoreDisplayField.vue';
  import ScoreCheckboxField from './base/ScoreCheckboxField.vue';
  import ScoreGridDisplay from './base/ScoreGridDisplay.vue';
  import ScoreTextField from './base/ScoreTextField.vue';

  type WordleScore = {
    attempts: number;
    enjoyed: boolean;
    beatable: boolean;
    attemptsGrid?: string;
  }

  export default defineComponent({
    name: 'WordleScore',
    components: {
      ScoreInputSection,
      ScoreDisplayField,
      ScoreCheckboxField,
      ScoreGridDisplay,
      ScoreTextField
    },
    setup() {
      const { fetchingData, sendingData, completed, error, fetchScore, postScore } = useScoreTracking();

      return {
        fetchingData,
        sendingData,
        completed,
        error,
        fetchScore,
        postScore
      };
    },
    data() {
      return {
        todaysScore: {} as WordleScore,
        pastedResult: '',
        submitError: null as string | null
      };
    },
    async created() {
      this.fetchWordleScore()
    },
    methods: {
      handlePaste(event: ClipboardEvent) {
        event.preventDefault();
        const pastedText = event.clipboardData?.getData('text');
        if (pastedText) {
          this.pastedResult = pastedText;
        }
      },
      parseWordle() {
        const lines = this.pastedResult.split('\n');
        const headerMatch = lines[0]?.match(/Wordle\s+[\d,]+\s+(\d+)\/6/);

        if (!headerMatch || !headerMatch[1]) {
          alert('Could not parse Wordle result. Make sure it\'s in the format: "Wordle 1,678 5/6"');
          return;
        }

        this.todaysScore.attempts = parseInt(headerMatch[1], 10);

        const emojiLines = lines.slice(1).filter(line => line.trim().length > 0);
        const gridRows: string[] = [];

        for (const line of emojiLines) {
          const emojis = Array.from(line).filter(char =>
            char === '⬛' || char === '🟨' || char === '🟩'
          );

          if (emojis.length > 0) {
            gridRows.push(emojis.join(''));
          }
        }

        if (gridRows.length > 0) {
          this.todaysScore.attemptsGrid = gridRows.join('|');
        }

        this.pastedResult = '';
      },
      async submitWordleScore() {
        this.submitError = null;
        const result = await this.postScore('/api/wordlescores', this.todaysScore);
        if (result.success) {
          this.fetchWordleScore();
        } else {
          this.submitError = result.message || 'Failed to submit score';
        }
      },
      async fetchWordleScore() {
        const data = await this.fetchScore('/api/wordlescores/');
        if (data) {
          this.todaysScore = data;
        }
      }
    }
  });
</script>

<style scoped>
  /* Component-specific styles only - shared styles are in assets/components.css and assets/buttons.css */
</style>
