import { flushPromises, mount, type VueWrapper } from '@vue/test-utils'
import { createPinia, setActivePinia } from 'pinia'
import { createMemoryHistory, type Router } from 'vue-router'
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import type { Component } from 'vue'

import { createAppRouter } from '@/router'
import { ApiError } from '@/services/apiError'
import { authService } from '@/services/authService'
import { aSession } from '@/test/fixtures'
import { alerts, buttonNamed } from '@/test/helpers'

import LoginView from './LoginView.vue'
import RegisterView from './RegisterView.vue'

vi.mock('@/services/authService', () => ({
  authService: { login: vi.fn(), register: vi.fn() },
}))

async function mountAt(view: Component, path: string) {
  const pinia = createPinia()
  setActivePinia(pinia)

  const router = createAppRouter(createMemoryHistory())
  await router.push(path)

  const wrapper = mount(view, { global: { plugins: [pinia, router] } })

  return { wrapper, router }
}

async function submit(wrapper: VueWrapper, values: Record<string, string>) {
  for (const [id, value] of Object.entries(values)) {
    await wrapper.find(`#${id}`).setValue(value)
  }

  await wrapper.find('form').trigger('submit')
  await flushPromises()
}

function arrivesAt(router: Router, fullPath: string) {
  return vi.waitFor(() => expect(router.currentRoute.value.fullPath).toBe(fullPath))
}

beforeEach(() => {
  vi.mocked(authService.login).mockReset().mockResolvedValue(aSession())
  vi.mocked(authService.register).mockReset().mockResolvedValue(aSession())
})

afterEach(() => vi.unstubAllEnvs())

describe('LoginView', () => {
  const credentials = { 'login-email': ' rafael@exemplo.com ', 'login-password': 'Senha@123' }

  it('asks for e-mail and password before calling the server', async () => {
    const { wrapper } = await mountAt(LoginView, '/entrar')

    await submit(wrapper, {})

    expect(alerts(wrapper)).toEqual(['Informe o e-mail.', 'Informe a senha.'])
    expect(authService.login).not.toHaveBeenCalled()
  })

  it('signs in and opens the agenda', async () => {
    const { wrapper, router } = await mountAt(LoginView, '/entrar')

    await submit(wrapper, credentials)

    expect(authService.login).toHaveBeenCalledWith({
      email: 'rafael@exemplo.com',
      password: 'Senha@123',
    })
    await arrivesAt(router, '/')
  })

  it('never follows a redirect to another site', async () => {
    const { wrapper, router } = await mountAt(
      LoginView,
      '/entrar?redirect=//site-malicioso.example',
    )

    await submit(wrapper, credentials)

    await arrivesAt(router, '/')
  })

  it('explains why the login was refused and stays on the page', async () => {
    vi.mocked(authService.login).mockRejectedValue(new ApiError('E-mail ou senha inválidos.', 401))
    const { wrapper, router } = await mountAt(LoginView, '/entrar')

    await submit(wrapper, credentials)

    expect(wrapper.text()).toContain('E-mail ou senha inválidos.')
    expect(router.currentRoute.value.name).toBe('login')
  })

  it('tells the user when the previous session expired', async () => {
    const { wrapper } = await mountAt(LoginView, '/entrar?expired=1')

    expect(wrapper.text()).toContain('Sua sessão expirou.')
  })

  it('offers the demo account only when it is enabled', async () => {
    const hidden = await mountAt(LoginView, '/entrar')
    expect(hidden.wrapper.text()).not.toContain('conta demo')

    vi.stubEnv('VITE_DEMO_ACCOUNT', 'true')
    const { wrapper, router } = await mountAt(LoginView, '/entrar')

    await buttonNamed(wrapper, 'Entrar com a conta demo').trigger('click')
    await flushPromises()

    expect(authService.login).toHaveBeenCalledWith({
      email: 'demo@agenda.dev',
      password: 'Demo@1234',
    })
    await arrivesAt(router, '/')
  })
})

describe('RegisterView', () => {
  const registration = {
    'register-name': ' Rafael Teste ',
    'register-email': 'rafael@exemplo.com',
    'register-password': 'Senha@123',
  }

  it('validates the data before calling the server', async () => {
    const { wrapper } = await mountAt(RegisterView, '/criar-conta')

    await submit(wrapper, {
      'register-name': 'R',
      'register-email': 'rafael@',
      'register-password': 'fraca',
    })

    expect(alerts(wrapper)).toEqual([
      'O nome deve ter entre 2 e 120 caracteres.',
      'Informe um e-mail válido.',
      'A senha deve ter entre 8 e 128 caracteres.',
    ])
    expect(authService.register).not.toHaveBeenCalled()
  })

  it('creates the account and opens the agenda', async () => {
    const { wrapper, router } = await mountAt(RegisterView, '/criar-conta')

    await submit(wrapper, registration)

    expect(authService.register).toHaveBeenCalledWith({
      name: 'Rafael Teste',
      email: 'rafael@exemplo.com',
      password: 'Senha@123',
    })
    await arrivesAt(router, '/')
  })

  it('flags the e-mail when it already has an account', async () => {
    vi.mocked(authService.register).mockRejectedValue(
      new ApiError('Já existe uma conta com este e-mail.', 409, 'User.EmailAlreadyRegistered'),
    )
    const { wrapper, router } = await mountAt(RegisterView, '/criar-conta')

    await submit(wrapper, registration)

    expect(alerts(wrapper)).toEqual(['Já existe uma conta com este e-mail.'])
    expect(router.currentRoute.value.name).toBe('register')
  })

  it('shows the field errors found by the server', async () => {
    vi.mocked(authService.register).mockRejectedValue(
      new ApiError('Dados inválidos', 400, null, {
        password: 'A senha deve conter letras e números.',
      }),
    )
    const { wrapper } = await mountAt(RegisterView, '/criar-conta')

    await submit(wrapper, registration)

    expect(alerts(wrapper)).toEqual(['A senha deve conter letras e números.'])
  })

  it('shows any other failure above the form', async () => {
    vi.mocked(authService.register).mockRejectedValue(new ApiError('Servidor fora do ar', 503))
    const { wrapper } = await mountAt(RegisterView, '/criar-conta')

    await submit(wrapper, registration)

    expect(wrapper.text()).toContain('Servidor fora do ar')
  })
})
