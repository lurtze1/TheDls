<template>
    <div class="display-section">
        <div class="display">
            <slot />

            <score-checkbox-field v-model="enjoyedValue"
                                  label="Was it enjoyable?"
                                  readonly />
            <score-checkbox-field v-model="beatableValue"
                                  label="Did it feel beatable?"
                                  readonly />
        </div>
    </div>
</template>

<script lang="ts">import { defineComponent } from 'vue';
import ScoreCheckboxField from './ScoreCheckboxField.vue';

export default defineComponent({
  name: 'ScoreDisplaySection',
  components: {
    ScoreCheckboxField
  },
  props: {
    enjoyed: {
      type: Boolean,
      required: true
    },
    beatable: {
      type: Boolean,
      required: true
    }
  },
  computed: {
    enjoyedValue(): boolean {
      return this.enjoyed;
    },
    beatableValue(): boolean {
      return this.beatable;
    }
  }
});</script>

<style scoped>
    /* Component-specific styles - shared styles are in assets/components.css */

    .display > div {
        display: flex;
        align-items: center;
        gap: var(--spacing-sm);
    }

    .display span {
        margin-left: auto;
    }

    .display a {
        margin-left: auto;
        color: var(--color-link);
        text-decoration: none;
    }

    .display a:hover {
        text-decoration: underline;
    }
</style>