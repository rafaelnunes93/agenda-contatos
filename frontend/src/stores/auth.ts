import { defineStore } from 'pinia'
import { computed, ref } from 'vue'

import { authService } from '@/services/authService'
import type { Credentials, Registration, Session } from '@/types/auth'

export const SESSION_STORAGE_KEY = 'agenda.session'

export const useAuthStore = defineStore('auth', () => {
  const session = ref<Session | null>(readStoredSession())

  const user = computed(() => session.value?.user ?? null)
  const token = computed(() => session.value?.accessToken ?? null)
  const isAuthenticated = computed(() => session.value !== null)

  async function login(credentials: Credentials): Promise<void> {
    start(await authService.login(credentials))
  }

  async function register(registration: Registration): Promise<void> {
    start(await authService.register(registration))
  }

  function logout(): void {
    session.value = null
    localStorage.removeItem(SESSION_STORAGE_KEY)
  }

  function start(newSession: Session): void {
    session.value = newSession
    localStorage.setItem(SESSION_STORAGE_KEY, JSON.stringify(newSession))
  }

  return { user, token, isAuthenticated, login, register, logout }
})

function readStoredSession(): Session | null {
  try {
    const stored = JSON.parse(localStorage.getItem(SESSION_STORAGE_KEY) ?? 'null') as Session | null

    return stored && new Date(stored.expiresAt) > new Date() ? stored : null
  } catch {
    return null
  }
}
