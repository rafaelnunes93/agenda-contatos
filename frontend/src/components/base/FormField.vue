<script setup lang="ts">
import { computed } from 'vue'

const props = defineProps<{
  label: string
  inputId: string
  error?: string
  hint?: string
}>()

const messageId = computed(() => {
  if (props.error) return `${props.inputId}-error`
  if (props.hint) return `${props.inputId}-hint`
  return undefined
})

const inputAttrs = computed(() => ({
  id: props.inputId,
  'aria-describedby': messageId.value,
  invalid: Boolean(props.error),
}))
</script>

<template>
  <div class="field">
    <label class="field__label" :for="inputId">{{ label }}</label>

    <slot v-bind="inputAttrs" />

    <small v-if="error" :id="messageId" class="field__message field__message--error" role="alert">
      {{ error }}
    </small>
    <small v-else-if="hint" :id="messageId" class="field__message">{{ hint }}</small>
  </div>
</template>

<style scoped>
.field {
  display: flex;
  flex-direction: column;
  gap: 0.4rem;
}

.field__label {
  font-size: 0.875rem;
  font-weight: 600;
  color: var(--ink);
}

.field__message {
  font-size: 0.8125rem;
  color: var(--ink-soft);
}

.field__message--error {
  color: var(--danger);
}
</style>
