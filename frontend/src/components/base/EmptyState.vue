<script setup lang="ts">
defineProps<{
  icon: string
  title: string
  description?: string
}>()
</script>

<template>
  <section class="empty-state">
    <span class="empty-state__icon" aria-hidden="true">
      <i :class="icon" />
    </span>
    <h2 class="empty-state__title">{{ title }}</h2>
    <p v-if="description" class="empty-state__description">{{ description }}</p>
    <div v-if="$slots.default" class="empty-state__actions">
      <slot />
    </div>
  </section>
</template>

<style scoped>
.empty-state {
  display: flex;
  flex-direction: column;
  align-items: flex-start;
  gap: 0.5rem;
  padding: 3rem 2rem 3.25rem;
}

.empty-state__icon {
  margin-bottom: 0.5rem;
  color: var(--pen);
}

.empty-state__icon i {
  font-size: 1.75rem;
}

.empty-state__title {
  font-size: 1.375rem;
  font-stretch: var(--wide);
  font-weight: 650;
  letter-spacing: -0.01em;
  line-height: 1.25;
}

.empty-state__description {
  max-width: 30rem;
  color: var(--ink-soft);
}

.empty-state__actions {
  display: flex;
  gap: 0.5rem;
  margin-top: 1rem;
}
</style>
