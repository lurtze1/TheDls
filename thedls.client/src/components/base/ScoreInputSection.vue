<template>
    <div class="input-section">
        <div class="inputs">
            <slot name="paste" />

            <div v-if="showFields" class="parsed-section">
                <slot name="fields" />

                <score-checkbox-field v-model="enjoyedValue"
                                      label="Was it enjoyable?" />
                <score-checkbox-field v-model="beatableValue"
                                      label="Did it feel beatable?" />

                <slot name="submit" />
            </div>
        </div>
    </div>
</template>

<script lang="ts">import { defineComponent } from 'vue';
import ScoreCheckboxField from './ScoreCheckboxField.vue';

export default defineComponent({
  name: 'ScoreInputSection',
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
    },
    showFields: {
      type: Boolean,
      default: false
    }
  },
  emits: ['update:enjoyed', 'update:beatable'],
  computed: {
    enjoyedValue: {
      get(): boolean {
        return this.enjoyed;
      },
      set(value: boolean) {
        this.$emit('update:enjoyed', value);
      }
    },
    beatableValue: {
      get(): boolean {
        return this.beatable;
      },
      set(value: boolean) {
        this.$emit('update:beatable', value);
      }
    }
  }
});</script>

<style scoped>
    /* Component-specific styles - shared styles are in assets/components.css and assets/buttons.css */
</style>