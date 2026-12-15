import type { Session } from '@/types/auth'
import type { Contact, Page } from '@/types/contact'

export function aContact(overrides: Partial<Contact> = {}): Contact {
  return {
    id: '0195a3c2-7b1e-7c3a-9a41-0f6f5c1d2e10',
    name: 'Marina Duarte',
    email: 'marina@exemplo.com',
    phone: '11988887777',
    createdAt: '2026-03-10T12:00:00Z',
    updatedAt: null,
    ...overrides,
  }
}

export function aPage(items: Contact[], overrides: Partial<Page<Contact>> = {}): Page<Contact> {
  return {
    items,
    page: 1,
    pageSize: 10,
    totalItems: items.length,
    totalPages: items.length > 0 ? 1 : 0,
    ...overrides,
  }
}

export function aSession(overrides: Partial<Session> = {}): Session {
  return {
    accessToken: 'jwt-token',
    expiresAt: new Date(Date.now() + 60 * 60 * 1000).toISOString(),
    user: { id: 'user-1', name: 'Rafael Teste', email: 'rafael@exemplo.com' },
    ...overrides,
  }
}
