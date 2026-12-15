import { beforeEach, describe, expect, it, vi } from 'vitest'

import { ApiError } from '@/services/apiError'
import { contactService } from '@/services/contactService'
import { aContact, aPage } from '@/test/fixtures'
import type { Contact, Page } from '@/types/contact'

import { useContacts } from './useContacts'

vi.mock('@/services/contactService', () => ({
  contactService: { search: vi.fn() },
}))

const searchMock = vi.mocked(contactService.search)

function deferred<T>() {
  let resolve!: (value: T) => void
  const promise = new Promise<T>((done) => (resolve = done))

  return { promise, resolve }
}

describe('useContacts', () => {
  beforeEach(() => searchMock.mockReset())

  it('loads the first page sorted by name', async () => {
    searchMock.mockResolvedValue(aPage([aContact()], { totalItems: 14 }))
    const list = useContacts()

    const loading = list.load()
    expect(list.isFirstLoad.value).toBe(true)
    await loading

    expect(searchMock).toHaveBeenCalledWith({
      search: '',
      page: 1,
      pageSize: 10,
      sortBy: 'name',
      sortDirection: 'asc',
    })
    expect(list.contacts.value).toHaveLength(1)
    expect(list.totalItems.value).toBe(14)
    expect(list.loading.value).toBe(false)
    expect(list.isFirstLoad.value).toBe(false)
  })

  it('goes back to the first page when searching or sorting', async () => {
    searchMock.mockResolvedValue(aPage([aContact()]))
    const list = useContacts()
    await list.goToPage(3, 20)

    await list.search('marina')
    expect(list.query).toMatchObject({ search: 'marina', page: 1, pageSize: 20 })
    expect(list.isSearching.value).toBe(true)

    await list.goToPage(2)
    await list.sort({ sortBy: 'createdAt', sortDirection: 'desc' })
    expect(list.query).toMatchObject({ sortBy: 'createdAt', sortDirection: 'desc', page: 1 })
  })

  it('keeps only the answer to the latest request', async () => {
    const slow = deferred<Page<Contact>>()
    const fast = deferred<Page<Contact>>()
    searchMock.mockReturnValueOnce(slow.promise).mockReturnValueOnce(fast.promise)
    const list = useContacts()

    const first = list.search('ma')
    const second = list.search('marina')
    fast.resolve(aPage([aContact({ name: 'Marina Duarte' })]))
    slow.resolve(aPage([aContact({ name: 'Marcelo Vidal' }), aContact({ name: 'Marina Duarte' })]))
    await Promise.all([first, second])

    expect(list.contacts.value.map((contact) => contact.name)).toEqual(['Marina Duarte'])
    expect(list.loading.value).toBe(false)
  })

  it('steps back when the current page no longer exists', async () => {
    searchMock
      .mockResolvedValueOnce(aPage([], { page: 2, totalItems: 10, totalPages: 1 }))
      .mockResolvedValueOnce(aPage([aContact()], { totalItems: 10 }))
    const list = useContacts()

    await list.goToPage(2)

    expect(list.query.page).toBe(1)
    expect(list.contacts.value).toHaveLength(1)
    expect(list.loading.value).toBe(false)
  })

  it('exposes the failure and recovers on the next load', async () => {
    searchMock.mockRejectedValueOnce(new ApiError('Servidor fora do ar', 503))
    const list = useContacts()

    await list.load()
    expect(list.error.value?.message).toBe('Servidor fora do ar')
    expect(list.loading.value).toBe(false)

    searchMock.mockResolvedValue(aPage([aContact()]))
    await list.load()
    expect(list.error.value).toBeNull()
    expect(list.contacts.value).toHaveLength(1)
  })
})
