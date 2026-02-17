<template>
  <div v-if="grid && grid.length > 0" class="grid-display">
    <div v-for="(row, index) in gridRows" :key="index" class="grid-row">
      <span v-for="(box, boxIndex) in row" :key="boxIndex" class="grid-box">{{ box }}</span>
    </div>
  </div>
</template>

<script lang="ts">import { defineComponent } from 'vue';

export default defineComponent({
  name: 'ScoreGridDisplay',
  props: {
    grid: {
      type: String,
      required: true
    },
    format: {
      type: String,
      enum: ['wordle', 'scrandle'],
      default: 'wordle'
    }
  },
  computed: {
    gridRows(): string[][] {
      if (!this.grid) return [];

      if (this.format === 'wordle') {
        // Wordle format: pipe-separated rows
        return this.grid.split('|').map(row => Array.from(row));
      } else if (this.format === 'scrandle') {
        // Scrandle format: single row of emoji
        return [Array.from(this.grid)];
      }

      return [];
    }
  }
});</script>

<style scoped>
  /* Component-specific styles - shared styles are in assets/components.css */
</style>
