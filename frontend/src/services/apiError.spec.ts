import { AxiosError, AxiosHeaders, type AxiosResponse } from 'axios'
import { describe, expect, it } from 'vitest'

import { ApiError, toApiError } from './apiError'

function httpFailure(status: number, data: unknown): AxiosError {
  const response = {
    status,
    data,
    headers: {},
    config: { headers: new AxiosHeaders() },
  } as AxiosResponse

  return new AxiosError('Request failed', 'ERR_BAD_REQUEST', response.config, null, response)
}

describe('toApiError', () => {
  it('reads the detail and code of a problem details response', () => {
    const error = toApiError(
      httpFailure(409, {
        title: 'Conflito',
        detail: 'Já existe um contato com este e-mail na sua agenda.',
        code: 'Contact.EmailAlreadyInUse',
      }),
    )

    expect(error).toMatchObject({
      message: 'Já existe um contato com este e-mail na sua agenda.',
      status: 409,
      code: 'Contact.EmailAlreadyInUse',
      hasFieldErrors: false,
    })
  })

  it('keeps the first message of each invalid field', () => {
    const error = toApiError(
      httpFailure(400, {
        title: 'Dados inválidos',
        errors: {
          name: ['Informe o nome.'],
          phone: ['O DDD informado não existe.', 'Outro erro.'],
          email: [],
        },
      }),
    )

    expect(error.hasFieldErrors).toBe(true)
    expect(error.fieldErrors).toEqual({
      name: 'Informe o nome.',
      phone: 'O DDD informado não existe.',
    })
    expect(error.message).toBe('Dados inválidos')
  })

  it('explains rate limiting in plain words', () => {
    expect(toApiError(httpFailure(429, '')).message).toMatch(/Muitas tentativas/)
  })

  it('falls back to a generic message when the body is not a problem details', () => {
    expect(toApiError(httpFailure(500, '<html>')).message).toBe(
      'Algo inesperado aconteceu. Tente novamente.',
    )
  })

  it('reports connection problems when there is no response', () => {
    const error = toApiError(new AxiosError('Network Error', 'ERR_NETWORK'))

    expect(error.status).toBeNull()
    expect(error.message).toMatch(/Não foi possível falar com o servidor/)
  })

  it('wraps anything else as an unexpected error', () => {
    expect(toApiError(new TypeError('boom')).message).toBe(
      'Algo inesperado aconteceu. Tente novamente.',
    )
  })

  it('returns the same instance when it is already an ApiError', () => {
    const original = new ApiError('Já tratado', 400)

    expect(toApiError(original)).toBe(original)
  })
})
