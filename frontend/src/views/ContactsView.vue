<script setup lang="ts">
import Button from 'primevue/button'
import Paginator, { type PageState } from 'primevue/paginator'
import { useConfirm } from 'primevue/useconfirm'
import { useToast } from 'primevue/usetoast'
import { computed, onMounted, ref, watch } from 'vue'

import EmptyState from '@/components/base/EmptyState.vue'
import ContactCardList from '@/components/contacts/ContactCardList.vue'
import ContactFormDialog from '@/components/contacts/ContactFormDialog.vue'
import ContactListSkeleton from '@/components/contacts/ContactListSkeleton.vue'
import ContactsToolbar from '@/components/contacts/ContactsToolbar.vue'
import ContactTable from '@/components/contacts/ContactTable.vue'
import AppShell from '@/components/layout/AppShell.vue'
import { DEFAULT_PAGE_SIZE, useContacts } from '@/composables/useContacts'
import { useDebouncedRef } from '@/composables/useDebouncedRef'
import { useMediaQuery } from '@/composables/useMediaQuery'
import { toApiError } from '@/services/apiError'
import { contactService } from '@/services/contactService'
import type { Contact } from '@/types/contact'

const SEARCH_DEBOUNCE_MS = 300
const PAGE_SIZES = [DEFAULT_PAGE_SIZE, 20, 50]

const toast = useToast()
const confirm = useConfirm()
const isCompact = useMediaQuery('(max-width: 760px)')

const {
  query,
  contacts,
  totalItems,
  loading,
  error,
  isSearching,
  isFirstLoad,
  load,
  search,
  goToPage,
  sort,
} = useContacts()

const searchTerm = ref('')
const debouncedSearchTerm = useDebouncedRef(searchTerm, SEARCH_DEBOUNCE_MS)

const formVisible = ref(false)
const editingContact = ref<Contact | null>(null)

const agendaIsEmpty = computed(() => totalItems.value === 0 && !isSearching.value)
const firstRecord = computed(() => (query.page - 1) * query.pageSize)

const summary = computed(() => {
  const count = totalItems.value

  if (isSearching.value) {
    return count === 1 ? '1 resultado' : `${count} resultados`
  }

  return count === 1 ? '1 contato na sua agenda' : `${count} contatos na sua agenda`
})

watch(debouncedSearchTerm, (term) => search(term))

onMounted(load)

function openCreateForm(): void {
  editingContact.value = null
  formVisible.value = true
}

function openEditForm(contact: Contact): void {
  editingContact.value = contact
  formVisible.value = true
}

async function onSaved(action: 'created' | 'updated'): Promise<void> {
  toast.add({
    severity: 'success',
    summary: action === 'created' ? 'Contato adicionado' : 'Contato atualizado',
    life: 3000,
  })

  await load()
}

function confirmRemoval(contact: Contact): void {
  confirm.require({
    header: 'Excluir contato?',
    message: `${contact.name} vai sair da sua agenda. Não dá para desfazer.`,
    rejectProps: { label: 'Cancelar', severity: 'secondary', variant: 'text' },
    acceptProps: { label: 'Excluir', severity: 'danger' },
    accept: () => remove(contact),
  })
}

async function remove(contact: Contact): Promise<void> {
  try {
    await contactService.remove(contact.id)
    toast.add({ severity: 'success', summary: 'Contato excluído', life: 3000 })
    await load()
  } catch (cause) {
    toast.add({
      severity: 'error',
      summary: 'Não foi possível excluir',
      detail: toApiError(cause).message,
      life: 6000,
    })
  }
}

function onPageChange(state: PageState): void {
  void goToPage(state.page + 1, state.rows)
}
</script>

<template>
  <AppShell>
    <header class="page-header">
      <div>
        <h1 class="page-header__title">Contatos</h1>
        <p v-if="!isFirstLoad && !error" class="page-header__summary" aria-live="polite">
          {{ summary }}
        </p>
      </div>
      <Button label="Novo contato" icon="pi pi-plus" @click="openCreateForm" />
    </header>

    <ContactsToolbar
      v-if="!agendaIsEmpty || loading"
      v-model:search="searchTerm"
      class="page-toolbar"
      :sort="query"
      :show-sort="isCompact"
      @sort="sort"
    />

    <section class="page-card">
      <ContactListSkeleton v-if="isFirstLoad" />

      <EmptyState
        v-else-if="error"
        icon="pi pi-wifi"
        title="Não deu para carregar seus contatos"
        :description="error.message"
      >
        <Button label="Tentar de novo" icon="pi pi-refresh" variant="outlined" @click="load" />
      </EmptyState>

      <EmptyState
        v-else-if="agendaIsEmpty"
        icon="pi pi-address-book"
        title="Sua agenda está vazia"
        description="Adicione o primeiro contato e ele aparece aqui, pronto para você ligar ou escrever."
      >
        <Button label="Adicionar contato" icon="pi pi-plus" @click="openCreateForm" />
      </EmptyState>

      <EmptyState
        v-else-if="totalItems === 0"
        icon="pi pi-search"
        :title="`Nada encontrado para “${query.search}”`"
        description="Confira a grafia ou busque por outro nome, e-mail ou telefone."
      >
        <Button label="Limpar busca" variant="outlined" @click="searchTerm = ''" />
      </EmptyState>

      <template v-else>
        <ContactCardList
          v-if="isCompact"
          :contacts="contacts"
          :loading="loading"
          @edit="openEditForm"
          @remove="confirmRemoval"
        />
        <ContactTable
          v-else
          :contacts="contacts"
          :sort="query"
          :loading="loading"
          @edit="openEditForm"
          @remove="confirmRemoval"
          @sort="sort"
        />

        <Paginator
          v-if="totalItems > DEFAULT_PAGE_SIZE"
          class="page-card__paginator"
          :first="firstRecord"
          :rows="query.pageSize"
          :total-records="totalItems"
          :rows-per-page-options="PAGE_SIZES"
          :template="
            isCompact
              ? 'PrevPageLink CurrentPageReport NextPageLink'
              : 'CurrentPageReport FirstPageLink PrevPageLink PageLinks NextPageLink LastPageLink RowsPerPageDropdown'
          "
          :current-page-report-template="
            isCompact ? '{currentPage} de {totalPages}' : '{first}–{last} de {totalRecords}'
          "
          @page="onPageChange"
        />
      </template>
    </section>

    <ContactFormDialog v-model:visible="formVisible" :contact="editingContact" @saved="onSaved" />
  </AppShell>
</template>

<style scoped>
.page-header {
  display: flex;
  align-items: flex-end;
  justify-content: space-between;
  gap: 1rem;
  margin-bottom: 1.75rem;
}

.page-header__title {
  font-size: clamp(1.875rem, 4vw, 2.5rem);
  font-stretch: var(--wide);
  font-weight: 700;
  line-height: 1.1;
  letter-spacing: -0.025em;
}

.page-header__summary {
  margin-top: 0.25rem;
  color: var(--ink-soft);
}

.page-toolbar {
  margin-bottom: 1rem;
}

.page-card {
  overflow: hidden;
  border: 1px solid var(--rule);
  border-radius: var(--radius);
  background: var(--sheet);
}

.page-card__paginator {
  border-top: 1px solid var(--rule-soft);
}

.page-card__paginator :deep(.p-paginator) {
  padding: 0.75rem 1rem;
  background: transparent;
}

.page-card__paginator :deep(.p-paginator-current) {
  color: var(--ink-soft);
  font-size: 0.875rem;
}

@media (max-width: 560px) {
  .page-header {
    align-items: center;
  }
}
</style>
