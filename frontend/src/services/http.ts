import axios from 'axios'

import { toApiError } from './apiError'

export interface SessionBinding {
  getToken: () => string | null
  onExpired: () => void
}

let session: SessionBinding = {
  getToken: () => null,
  onExpired: () => {},
}

export const http = axios.create({
  baseURL: import.meta.env.VITE_API_URL ?? '/api/v1',
  timeout: 15_000,
})

export function bindSession(binding: SessionBinding): void {
  session = binding
}

http.interceptors.request.use((config) => {
  const token = session.getToken()

  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }

  return config
})

http.interceptors.response.use(
  (response) => response,
  (error: unknown) => {
    const apiError = toApiError(error)

    if (apiError.status === 401 && session.getToken()) {
      session.onExpired()
    }

    return Promise.reject(apiError)
  },
)
