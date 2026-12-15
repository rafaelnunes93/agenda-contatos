<script setup lang="ts">
import Button from 'primevue/button'
import IconField from 'primevue/iconfield'
import InputIcon from 'primevue/inputicon'
import InputText from 'primevue/inputtext'
import Select from 'primevue/select'
import { computed } from 'vue'

import type { ContactSort, ContactSortField, SortDirection } from '@/types/contact'

const search = defineModel<string>('search', { required: true })

const props = defineProps<{
  sort: ContactSort
  showSort?: boolean
}>()

const emit = defineEmits<{ sort: [sort: ContactSort] }>()

const sortOptions = [
  { label: 'Nome (A–Z)', value: 'name:asc' },
  { label: 'Nome (Z–A)', value: 'name:desc' },
  { label: 'Mais recentes', value: 'createdAt:desc' },
  { label: 'Mais antigos', value: 'createdAt:asc' },
  { label: 'E-mail (A–Z)', value: 'email:asc' },
  { label: 'E-mail (Z–A)', value: 'email:desc' },
]

const selectedSort = computed(() => `${props.sort.sortBy}:${props.sort.sortDirection}`)

function onSortChange(value: string): void {
  const [sortBy, sortDirection] = value.split(':') as [ContactSortField, SortDirection]
  emit('sort', { sortBy, sortDirection })
}
</script>

<template>
  <div class="toolbar">
    <IconField class="toolbar__search">
      <InputIcon class="pi pi-search" />
      <InputText
        v-model="search"
        type="search"
        placeholder="Buscar por nome, e-mail ou telefone"
        aria-label="Buscar contatos"
        maxlength="100"
        fluid
      />
      <Button
        v-if="search"
        class="toolbar__clear"
        icon="pi pi-times"
        severity="secondary"
        variant="text"
        rounded
        size="small"
        aria-label="Limpar busca"
        @click="search = ''"
      />
    </IconField>

    <Select
      v-if="showSort"
      class="toolbar__sort"
      :model-value="selectedSort"
      :options="sortOptions"
      option-label="label"
      option-value="value"
      aria-label="Ordenar contatos"
      @update:model-value="onSortChange"
    />
  </div>
</template>

<style scoped>
.toolbar {
  display: flex;
  gap: 0.75rem;
}

.toolbar__search {
  position: relative;
  flex: 1;
  max-width: 26rem;
}

.toolbar__search :deep(input) {
  padding-right: 2.5rem;
}

.toolbar__search :deep(input::-webkit-search-cancel-button) {
  display: none;
}

.toolbar__clear {
  position: absolute;
  top: 50%;
  right: 0.25rem;
  transform: translateY(-50%);
}

.toolbar__sort {
  min-width: 11rem;
}

@media (max-width: 560px) {
  .toolbar {
    flex-direction: column;
  }

  .toolbar__search {
    max-width: none;
  }
}
</style>
