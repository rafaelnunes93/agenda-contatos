import { beforeEach, describe, expect, it, vi } from 'vitest'

import { aContact, aPage } from '@/test/fixtures'
import type { ContactQuery } from '@/types/contact'

import { authService } from './authService'
import { contactService } from './contactService'
import { http } from './http'

const query: ContactQuery = {
  search: '',
  page: 2,
  pageSize: 20,
  sortBy: 'email',
  sortDirection: 'desc',
}
const input = { name: 'Marina Duarte', email: 'marina@exemplo.com', phone: '11988887777' }

describe('contactService', () => {
  beforeEach(() => {
    vi.spyOn(http, 'get').mockResolvedValue({ data: aPage([aContact()]) })
    vi.spyOn(http, 'post').mockResolvedValue({ data: { id: 'new-id' } })
    vi.spyOn(http, 'put').mockResolvedValue({})
    vi.spyOn(http, 'delete').mockResolvedValue({})
  })

  it('searches with paging and sorting, leaving out a blank term', async () => {
    const page = await contactService.search(query)

    expect(http.get).toHaveBeenCalledWith('/contacts', {
      params: { page: 2, pageSize: 20, sortBy: 'email', sortDirection: 'desc' },
    })
    expect(page.items).toHaveLength(1)
  })

  it('sends the trimmed search term', async () => {
    await contactService.search({ ...query, search: '  marina ' })

    expect(http.get).toHaveBeenCalledWith('/contacts', {
      params: expect.objectContaining({ search: 'marina' }),
    })
  })

  it('creates a contact and returns its id', async () => {
    await expect(contactService.create(input)).resolves.toBe('new-id')
    expect(http.post).toHaveBeenCalledWith('/contacts', input)
  })

  it('updates and removes by id', async () => {
    await contactService.update('abc', input)
    await contactService.remove('abc')

    expect(http.put).toHaveBeenCalledWith('/contacts/abc', input)
    expect(http.delete).toHaveBeenCalledWith('/contacts/abc')
  })
})

describe('authService', () => {
  it('posts credentials to the auth endpoints', async () => {
    const post = vi.spyOn(http, 'post').mockResolvedValue({ data: { accessToken: 'jwt' } })
    const credentials = { email: 'rafael@exemplo.com', password: 'Senha@123' }

    await authService.login(credentials)
    await authService.register({ ...credentials, name: 'Rafael Teste' })

    expect(post).toHaveBeenNthCalledWith(1, '/auth/login', credentials)
    expect(post).toHaveBeenNthCalledWith(2, '/auth/register', {
      ...credentials,
      name: 'Rafael Teste',
    })
  })
})
