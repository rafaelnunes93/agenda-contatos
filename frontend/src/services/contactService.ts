import type { Contact, ContactInput, ContactQuery, Page } from '@/types/contact'

import { http } from './http'

export const contactService = {
  async search(query: ContactQuery): Promise<Page<Contact>> {
    const { search, ...paging } = query
    const params = search.trim() ? { ...paging, search: search.trim() } : paging

    const { data } = await http.get<Page<Contact>>('/contacts', { params })
    return data
  },

  async create(input: ContactInput): Promise<string> {
    const { data } = await http.post<{ id: string }>('/contacts', input)
    return data.id
  },

  async update(id: string, input: ContactInput): Promise<void> {
    await http.put(`/contacts/${id}`, input)
  },

  async remove(id: string): Promise<void> {
    await http.delete(`/contacts/${id}`)
  },
}
