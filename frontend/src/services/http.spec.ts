import { AxiosError, type AxiosResponse, type InternalAxiosRequestConfig } from 'axios'
import { afterEach, describe, expect, it, vi } from 'vitest'

import { ApiError } from './apiError'
import { bindSession, http } from './http'

function respondWith(status: number, data: unknown = {}) {
  const sent: InternalAxiosRequestConfig[] = []

  http.defaults.adapter = async (config) => {
    sent.push(config)
    const response = { status, data, statusText: '', headers: {}, config } as AxiosResponse

    if (status >= 400) {
      throw new AxiosError('Request failed', 'ERR_BAD_REQUEST', config, null, response)
    }

    return response
  }

  return sent
}

describe('http client', () => {
  afterEach(() => bindSession({ getToken: () => null, onExpired: () => {} }))

  it('sends the access token when there is a session', async () => {
    const sent = respondWith(200)
    bindSession({ getToken: () => 'jwt-token', onExpired: vi.fn() })

    await http.get('/contacts')

    expect(sent[0].headers.Authorization).toBe('Bearer jwt-token')
  })

  it('sends no credentials for anonymous requests', async () => {
    const sent = respondWith(200)

    await http.post('/auth/login', {})

    expect(sent[0].headers.Authorization).toBeUndefined()
  })

  it('rejects failures as ApiError', async () => {
    respondWith(404, { detail: 'Contato não encontrado.', code: 'Contact.NotFound' })

    await expect(http.get('/contacts/1')).rejects.toMatchObject({
      name: 'ApiError',
      status: 404,
      message: 'Contato não encontrado.',
      code: 'Contact.NotFound',
    })
    await expect(http.get('/contacts/1')).rejects.toBeInstanceOf(ApiError)
  })

  it('ends the session when the token is no longer accepted', async () => {
    respondWith(401)
    const onExpired = vi.fn()
    bindSession({ getToken: () => 'expired-token', onExpired })

    await expect(http.get('/contacts')).rejects.toMatchObject({ status: 401 })

    expect(onExpired).toHaveBeenCalledOnce()
  })

  it('does not treat a refused login as an expired session', async () => {
    respondWith(401, { detail: 'E-mail ou senha inválidos.' })
    const onExpired = vi.fn()
    bindSession({ getToken: () => null, onExpired })

    await expect(http.post('/auth/login', {})).rejects.toMatchObject({
      message: 'E-mail ou senha inválidos.',
    })

    expect(onExpired).not.toHaveBeenCalled()
  })
})
