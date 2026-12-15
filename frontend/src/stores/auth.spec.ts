import { createPinia, setActivePinia } from 'pinia'
import { beforeEach, describe, expect, it, vi } from 'vitest'

import { authService } from '@/services/authService'
import { aSession } from '@/test/fixtures'

import { SESSION_STORAGE_KEY, useAuthStore } from './auth'

vi.mock('@/services/authService', () => ({
  authService: { login: vi.fn(), register: vi.fn() },
}))

describe('auth store', () => {
  beforeEach(() => setActivePinia(createPinia()))

  it('starts signed out', () => {
    const auth = useAuthStore()

    expect(auth.isAuthenticated).toBe(false)
    expect(auth.user).toBeNull()
    expect(auth.token).toBeNull()
  })

  it('keeps the session after a login', async () => {
    const session = aSession()
    vi.mocked(authService.login).mockResolvedValue(session)
    const auth = useAuthStore()

    await auth.login({ email: 'rafael@exemplo.com', password: 'Senha@123' })

    expect(auth.isAuthenticated).toBe(true)
    expect(auth.user).toEqual(session.user)
    expect(auth.token).toBe(session.accessToken)
    expect(JSON.parse(localStorage.getItem(SESSION_STORAGE_KEY)!)).toEqual(session)
  })

  it('signs in right after registering', async () => {
    vi.mocked(authService.register).mockResolvedValue(aSession())
    const auth = useAuthStore()

    await auth.register({
      name: 'Rafael Teste',
      email: 'rafael@exemplo.com',
      password: 'Senha@123',
    })

    expect(auth.isAuthenticated).toBe(true)
  })

  it('stays signed out when the credentials are refused', async () => {
    vi.mocked(authService.login).mockRejectedValue(new Error('E-mail ou senha inválidos.'))
    const auth = useAuthStore()

    await expect(auth.login({ email: 'rafael@exemplo.com', password: 'errada' })).rejects.toThrow()

    expect(auth.isAuthenticated).toBe(false)
    expect(localStorage.getItem(SESSION_STORAGE_KEY)).toBeNull()
  })

  it('forgets everything on logout', async () => {
    vi.mocked(authService.login).mockResolvedValue(aSession())
    const auth = useAuthStore()
    await auth.login({ email: 'rafael@exemplo.com', password: 'Senha@123' })

    auth.logout()

    expect(auth.isAuthenticated).toBe(false)
    expect(localStorage.getItem(SESSION_STORAGE_KEY)).toBeNull()
  })

  it('restores a stored session that is still valid', () => {
    localStorage.setItem(SESSION_STORAGE_KEY, JSON.stringify(aSession()))

    expect(useAuthStore().isAuthenticated).toBe(true)
  })

  it.each([
    ['expired', JSON.stringify(aSession({ expiresAt: '2020-01-01T00:00:00Z' }))],
    ['corrupted', '{not json'],
  ])('ignores a stored session that is %s', (_, stored) => {
    localStorage.setItem(SESSION_STORAGE_KEY, stored)

    expect(useAuthStore().isAuthenticated).toBe(false)
  })
})
