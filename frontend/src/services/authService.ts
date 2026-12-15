import type { Credentials, Registration, Session } from '@/types/auth'

import { http } from './http'

export const authService = {
  async login(credentials: Credentials): Promise<Session> {
    const { data } = await http.post<Session>('/auth/login', credentials)
    return data
  },

  async register(registration: Registration): Promise<Session> {
    const { data } = await http.post<Session>('/auth/register', registration)
    return data
  },
}
