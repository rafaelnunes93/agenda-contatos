<script setup lang="ts">
import Column from 'primevue/column'
import DataTable, { type DataTableSortEvent } from 'primevue/datatable'
import { computed } from 'vue'

import { formatDate } from '@/domain/date'
import { leadingLetters } from '@/domain/letterIndex'
import type { Contact, ContactSort, ContactSortField } from '@/types/contact'

import ContactPhone from './ContactPhone.vue'
import ContactRowActions from './ContactRowActions.vue'

const props = defineProps<{
  contacts: Contact[]
  sort: ContactSort
  loading?: boolean
}>()

const emit = defineEmits<{
  edit: [contact: Contact]
  remove: [contact: Contact]
  sort: [sort: ContactSort]
}>()

const letters = computed(() => leadingLetters(props.contacts.map((contact) => contact.name)))
const sortOrder = computed(() => (props.sort.sortDirection === 'asc' ? 1 : -1))

function onSort(event: DataTableSortEvent): void {
  emit('sort', {
    sortBy: event.sortField as ContactSortField,
    sortDirection: event.sortOrder === -1 ? 'desc' : 'asc',
  })
}
</script>

<template>
  <DataTable
    class="contact-table"
    :value="contacts"
    data-key="id"
    lazy
    :loading="loading"
    :sort-field="sort.sortBy"
    :sort-order="sortOrder"
    @sort="onSort"
  >
    <Column class="contact-table__index">
      <template #header>
        <span class="sr-only">Inicial</span>
      </template>
      <template #body="{ index }">
        <span v-if="letters[index]" class="contact-table__letter" aria-hidden="true">
          {{ letters[index] }}
        </span>
      </template>
    </Column>

    <Column field="name" header="Nome" sortable>
      <template #body="{ data }">
        <span class="contact-table__name">{{ data.name }}</span>
      </template>
    </Column>

    <Column field="email" header="E-mail" sortable>
      <template #body="{ data }">
        <a class="contact-table__email" :href="`mailto:${data.email}`">{{ data.email }}</a>
      </template>
    </Column>

    <Column field="phone" header="Telefone">
      <template #body="{ data }">
        <ContactPhone :phone="data.phone" />
      </template>
    </Column>

    <Column field="createdAt" header="Adicionado em" sortable>
      <template #body="{ data }">
        <time class="contact-table__date tabular" :datetime="data.createdAt">
          {{ formatDate(data.createdAt) }}
        </time>
      </template>
    </Column>

    <Column class="contact-table__actions">
      <template #header>
        <span class="sr-only">Ações</span>
      </template>
      <template #body="{ data }">
        <ContactRowActions
          :contact="data"
          @edit="emit('edit', $event)"
          @remove="emit('remove', $event)"
        />
      </template>
    </Column>
  </DataTable>
</template>

<style scoped>
.contact-table :deep(.p-datatable-thead > tr > th) {
  padding: 0.75rem 1.25rem;
  background: transparent;
  border-color: var(--rule);
  color: var(--ink-soft);
  font-size: 0.8125rem;
  font-weight: 500;
}

.contact-table :deep(.p-datatable-tbody > tr) {
  background: transparent;
}

.contact-table :deep(.p-datatable-tbody > tr:hover) {
  background: var(--pen-wash);
}

.contact-table :deep(.p-datatable-tbody > tr > td) {
  height: 3.5rem;
  padding: 0.5rem 1.25rem;
  border-color: var(--rule-soft);
}

.contact-table :deep(.p-datatable-tbody > tr:last-child > td) {
  border-bottom: 0;
}

.contact-table :deep(.p-datatable-thead > tr > th.contact-table__index),
.contact-table :deep(.p-datatable-tbody > tr > td.contact-table__index) {
  width: 4.25rem;
  padding-right: 0;
  padding-left: 0;
  border-right: 1px solid var(--margin);
  text-align: center;
}

.contact-table :deep(.contact-table__actions) {
  width: 6.5rem;
}

.contact-table__letter {
  color: var(--pen);
  font-size: 1.375rem;
  font-stretch: var(--wide);
  font-weight: 750;
  line-height: 1;
}

.contact-table__name {
  font-weight: 600;
}

.contact-table__email {
  color: var(--ink-soft);
  text-decoration: none;
  word-break: break-all;
}

.contact-table__email:hover {
  color: var(--pen);
  text-decoration: underline;
}

.contact-table__date {
  color: var(--ink-soft);
  white-space: nowrap;
}
</style>
