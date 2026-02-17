<template>
    <div class="text-field">
        <label v-if="label">{{ label }}</label>
        <input v-if="!readonly"
               type="text"
               :value="modelValue"
               :placeholder="placeholder"
               @input="onInput">
        <span v-else class="text-display">{{ modelValue || '—' }}</span>
    </div>
</template>

<script lang="ts">import { defineComponent } from 'vue';

export default defineComponent({
  name: 'ScoreTextField',
  props: {
    label: {
      type: String,
      default: ''
    },
    modelValue: {
      type: String,
      required: true
    },
    placeholder: {
      type: String,
      default: ''
    },
    readonly: {
      type: Boolean,
      default: false
    }
  },
  emits: ['update:modelValue'],
  methods: {
    onInput(event: Event) {
      const target = event.target as HTMLInputElement;
      this.$emit('update:modelValue', target.value);
    }
  }
});</script>

<style scoped>
    /* Component-specific styles - shared styles are in assets/components.css and assets/base.css */
</style>