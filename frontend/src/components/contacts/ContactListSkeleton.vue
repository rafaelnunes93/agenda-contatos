<script setup lang="ts">
import Skeleton from 'primevue/skeleton'

withDefaults(defineProps<{ rows?: number }>(), { rows: 6 })
</script>

<template>
  <div class="list-skeleton" aria-busy="true" aria-label="Carregando contatos">
    <div v-for="row in rows" :key="row" class="list-skeleton__row">
      <Skeleton width="1.5rem" height="1.5rem" />
      <div class="list-skeleton__lines">
        <Skeleton width="38%" height="0.875rem" />
        <Skeleton width="58%" height="0.75rem" />
      </div>
    </div>
  </div>
</template>

<style scoped>
.list-skeleton__row {
  display: flex;
  align-items: center;
  gap: 1.75rem;
  padding: 0.875rem 1.25rem 0.875rem 1.375rem;
}

.list-skeleton__row + .list-skeleton__row {
  border-top: 1px solid var(--rule-soft);
}

.list-skeleton__lines {
  display: flex;
  flex: 1;
  flex-direction: column;
  gap: 0.5rem;
}
</style>
