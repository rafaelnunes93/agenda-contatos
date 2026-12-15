import { createPinia, setActivePinia } from 'pinia'
import { createMemoryHistory } from 'vue-router'
import { beforeEach, describe, expect, it } from 'vitest'

import { SESSION_STORAGE_KEY } from '@/stores/auth'
import { aSession } from '@/test/fixtures'

import { createAppRouter } from './index'

function signIn(): void {
  localStorage.setItem(SESSION_STORAGE_KEY, JSON.stringify(aSession()))
}

async function navigateTo(path: string) {
  setActivePinia(createPinia())
  const router = createAppRouter(createMemoryHistory())

  await router.push(path)

  return router.currentRoute.value
}

describe('router guards', () => {
  beforeEach(() => localStorage.clear())

  it('sends visitors to the login page', async () => {
    const route = await navigateTo('/')

    expect(route.name).toBe('login')
    expect(route.query).toEqual({})
  })

  it('opens the agenda for signed-in users', async () => {
    signIn()

    expect((await navigateTo('/')).name).toBe('contacts')
  })

  it.each(['/entrar', '/criar-conta'])('keeps signed-in users away from %s', async (path) => {
    signIn()

    expect((await navigateTo(path)).name).toBe('contacts')
  })

  it('lets visitors reach the sign-up page', async () => {
    expect((await navigateTo('/criar-conta')).name).toBe('register')
  })

  it('treats unknown addresses as the agenda', async () => {
    signIn()

    expect((await navigateTo('/pagina-que-nao-existe')).name).toBe('contacts')
  })
})
