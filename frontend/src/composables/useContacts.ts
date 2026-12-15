import { computed, reactive, readonly, ref, shallowRef } from 'vue'

import { toApiError, type ApiError } from '@/services/apiError'
import { contactService } from '@/services/contactService'
import type { Contact, ContactQuery, ContactSort, Page } from '@/types/contact'

export const DEFAULT_PAGE_SIZE = 10

export function useContacts() {
  const query = reactive<ContactQuery>({
    search: '',
    page: 1,
    pageSize: DEFAULT_PAGE_SIZE,
    sortBy: 'name',
    sortDirection: 'asc',
  })

  const result = shallowRef<Page<Contact> | null>(null)
  const loading = ref(false)
  const error = ref<ApiError | null>(null)

  let latestRequest = 0

  const contacts = computed(() => result.value?.items ?? [])
  const totalItems = computed(() => result.value?.totalItems ?? 0)
  const isSearching = computed(() => query.search.trim() !== '')
  const isFirstLoad = computed(() => loading.value && result.value === null)

  async function load(): Promise<void> {
    const request = ++latestRequest

    loading.value = true
    error.value = null

    try {
      const page = await contactService.search({ ...query })

      if (request !== latestRequest) {
        return
      }

      if (page.items.length === 0 && page.totalItems > 0) {
        query.page = page.totalPages
        return await load()
      }

      result.value = page
    } catch (cause) {
      if (request === latestRequest) {
        error.value = toApiError(cause)
      }
    } finally {
      if (request === latestRequest) {
        loading.value = false
      }
    }
  }

  function search(term: string): Promise<void> {
    query.search = term
    query.page = 1
    return load()
  }

  function goToPage(page: number, pageSize = query.pageSize): Promise<void> {
    query.page = page
    query.pageSize = pageSize
    return load()
  }

  function sort({ sortBy, sortDirection }: ContactSort): Promise<void> {
    query.sortBy = sortBy
    query.sortDirection = sortDirection
    query.page = 1
    return load()
  }

  return {
    query: readonly(query),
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
  }
}
