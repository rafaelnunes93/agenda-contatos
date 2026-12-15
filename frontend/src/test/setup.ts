import { config } from '@vue/test-utils'
import PrimeVue from 'primevue/config'
import { afterEach, vi } from 'vitest'

config.global.plugins = [[PrimeVue, { theme: 'none' }]]

Object.defineProperty(window, 'matchMedia', {
  writable: true,
  value: (query: string) => ({
    matches: false,
    media: query,
    addEventListener: vi.fn(),
    removeEventListener: vi.fn(),
  }),
})

afterEach(() => {
  localStorage.clear()
})
