export interface Contact {
  id: string
  name: string
  email: string
  phone: string
  createdAt: string
  updatedAt: string | null
}

export interface ContactInput {
  name: string
  email: string
  phone: string
}

export type ContactSortField = 'name' | 'email' | 'createdAt'
export type SortDirection = 'asc' | 'desc'

export interface ContactSort {
  sortBy: ContactSortField
  sortDirection: SortDirection
}

export interface ContactQuery extends ContactSort {
  search: string
  page: number
  pageSize: number
}

export interface Page<T> {
  items: T[]
  page: number
  pageSize: number
  totalItems: number
  totalPages: number
}
