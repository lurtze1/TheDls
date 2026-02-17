<template>
    <div class="display-field">
        <label v-if="label">{{ label }}</label>
        <span class="value">{{ value }}</span>
    </div>
</template>

<script lang="ts">import { defineComponent } from 'vue';

export default defineComponent({
  name: 'ScoreDisplayField',
  props: {
    label: {
      type: String,
      default: ''
    },
    value: {
      type: String,
      required: true
    }
  }
});</script>

<style scoped>
    /* Component-specific styles - shared styles are in assets/components.css */
</style>
