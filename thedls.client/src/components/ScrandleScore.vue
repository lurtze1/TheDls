<template>
  <div class="score-card scrandle-score">
    <h1>Scrandle Score</h1>

    <div v-if="fetchingData" class="loading">
      Loading...
    </div>
    <div v-if="completed" class="content">
      <score-display-field label="Score:" :value="`${todaysScore.score}/${maxScore}`" />
      <score-checkbox-field v-model="todaysScore.enjoyed"
                            label="Was it enjoyable?"
                            readonly />
      <score-checkbox-field v-model="todaysScore.beatable"
                            label="Did it feel beatable?"
                            readonly />
      <score-grid-display v-if="todaysScore.resultGrid"
                          :grid="todaysScore.resultGrid"
                          format="scrandle" />
    </div>
    <score-input-section v-if="!completed"
                         :enjoyed="todaysScore.enjoyed"
                         :beatable="todaysScore.beatable"
                         :show-fields="todaysScore.score > 0"
                         @update:enjoyed="todaysScore.enjoyed = $event"
                         @update:beatable="todaysScore.beatable = $event">
      <template #paste>
        <div>
          <label>Paste your Scrandle result:</label>
          <textarea v-model="pastedResult"
                    @paste="handlePaste"
                    placeholder="Paste your Scrandle result here (e.g., 🟩🟩🟥🟩🟩🟩🟥🟥🟩🟩 7/10 | 2026-01-22 | https://scrandle.com)">
          </textarea>
          <button v-if="pastedResult" @click="parseScrandle">Parse Result</button>
        </div>
      </template>

      <template #fields>
        <score-display-field label="Score:" :value="`${todaysScore.score}/${maxScore}`" />
        <score-grid-display v-if="todaysScore.resultGrid"
                            :grid="todaysScore.resultGrid"
                            format="scrandle" />
      </template>

      <template #submit>
        <button @click="submitScore" class="submit-btn">Submit</button>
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

  type ScrandleScore = {
    score: number;
    maxScore: number;
    enjoyed: boolean;
    beatable: boolean;
    resultGrid: string;
  }

  export default defineComponent({
    name: 'ScrandleScore',
    components: {
      ScoreInputSection,
      ScoreDisplayField,
      ScoreCheckboxField,
      ScoreGridDisplay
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
        todaysScore: {} as ScrandleScore,
        pastedResult: '',
        maxScore: 10,
        submitError: null as string | null
      };
    },
    async created() {
      this.todaysScore = await this.fetchScore('/api/scrandlescores/') ?? {};
    },
    watch: {
      '$route': async function () {
        const data = await this.fetchScore('/api/scrandlescores/') ?? {};
        if (data) {
          this.todaysScore = data;
        }
      }
    },
    methods: {
      handlePaste(event: ClipboardEvent) {
        event.preventDefault();
        const pastedText = event.clipboardData?.getData('text');
        if (pastedText) {
          this.pastedResult = pastedText;
        }
      },
      parseScrandle() {
        // Format: 🟩🟩🟥🟩🟩🟩🟥🟥🟩🟩 7/10 | 2026-01-22 | https://scrandle.com
        const gridMatch = this.pastedResult.match(/^([\u2B1B🟥🟩]+)\s+(\d+)\/(\d+)\s*\|\s*(\d{4}-\d{2}-\d{2})\s*\|\s*(https?:\/\/\S+)/m);

        if (!gridMatch || !gridMatch[1] || !gridMatch[2] || !gridMatch[3]) {
          alert('Could not parse Scrandle result. Make sure it\'s in the format: "🟩🟩🟥🟩🟩🟩🟥🟥🟩🟩 7/10 | 2026-01-22 | https://scrandle.com"');
          return;
        }

        this.todaysScore.resultGrid = gridMatch[1];
        this.todaysScore.score = parseInt(gridMatch[2], 10);

        this.pastedResult = '';
      },
      async submitScore() {
        this.submitError = null;
        const result = await this.postScore('/api/scrandlescores', this.todaysScore);
        if (result.success) {
          const data = await this.fetchScore('/api/scrandlescores');
          if (data) {
            this.todaysScore = data;
          }
        } else {
          this.submitError = result.message || 'Failed to submit score';
        }
      }
    }
  });
</script>

<style scoped>
  /* Component-specific styles only - shared styles are in assets/components.css and assets/buttons.css */
</style>
