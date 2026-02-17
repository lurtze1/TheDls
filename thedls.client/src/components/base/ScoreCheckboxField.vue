<template>
    <div class="checkbox-field">
        <span v-if="readonly" class="checkbox-display">
            {{ modelValue ? '✓' : '✗' }}
        </span>
        <input v-else type="checkbox" :checked="modelValue" @change="onCheckboxChange">
        <label>{{ label }}</label>
    </div>
</template>

<script lang="ts">import { defineComponent } from 'vue';

export default defineComponent({
  name: 'ScoreCheckboxField',
  props: {
    label: {
      type: String,
      required: true
    },
    modelValue: {
      type: Boolean,
      required: true
    },
    readonly: {
      type: Boolean,
      default: false
    }
  },
  emits: ['update:modelValue'],
  methods: {
    onCheckboxChange(event: Event) {
      const target = event.target as HTMLInputElement;
      this.$emit('update:modelValue', target.checked);
    }
  }
});</script>

<style scoped>
    /* Component-specific styles - shared styles are in assets/components.css */
</style>