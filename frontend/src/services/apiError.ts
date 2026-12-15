import { isAxiosError } from 'axios'

export type FieldErrors = Record<string, string>

interface ProblemDetails {
  title?: string
  detail?: string
  code?: string
  errors?: Record<string, string[]>
}

const OFFLINE_MESSAGE =
  'Não foi possível falar com o servidor. Verifique sua conexão e tente de novo.'
const UNEXPECTED_MESSAGE = 'Algo inesperado aconteceu. Tente novamente.'
const TOO_MANY_REQUESTS_MESSAGE =
  'Muitas tentativas em pouco tempo. Aguarde um minuto e tente de novo.'

export class ApiError extends Error {
  readonly status: number | null
  readonly code: string | null
  readonly fieldErrors: FieldErrors

  constructor(
    message: string,
    status: number | null = null,
    code: string | null = null,
    fieldErrors: FieldErrors = {},
  ) {
    super(message)
    this.name = 'ApiError'
    this.status = status
    this.code = code
    this.fieldErrors = fieldErrors
  }

  get hasFieldErrors(): boolean {
    return Object.keys(this.fieldErrors).length > 0
  }
}

export function toApiError(error: unknown): ApiError {
  if (error instanceof ApiError) {
    return error
  }

  if (!isAxiosError(error)) {
    return new ApiError(UNEXPECTED_MESSAGE)
  }

  if (!error.response) {
    return new ApiError(OFFLINE_MESSAGE)
  }

  const { status } = error.response
  const problem = asProblemDetails(error.response.data)

  if (status === 429) {
    return new ApiError(TOO_MANY_REQUESTS_MESSAGE, status)
  }

  return new ApiError(
    problem.detail ?? problem.title ?? UNEXPECTED_MESSAGE,
    status,
    problem.code ?? null,
    firstMessagePerField(problem.errors),
  )
}

function asProblemDetails(data: unknown): ProblemDetails {
  return typeof data === 'object' && data !== null ? (data as ProblemDetails) : {}
}

function firstMessagePerField(errors: ProblemDetails['errors'] = {}): FieldErrors {
  return Object.fromEntries(
    Object.entries(errors)
      .filter(([, messages]) => messages.length > 0)
      .map(([field, messages]) => [field, messages[0]]),
  )
}
