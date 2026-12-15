import { effectScope, nextTick, ref } from 'vue'
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'

import { contactValidators } from '@/domain/contact'

import { useDebouncedRef } from './useDebouncedRef'
import { useForm } from './useForm'
import { useMediaQuery } from './useMediaQuery'

describe('useForm', () => {
  const emptyContact = { name: '', email: '', phone: '' }

  it('reports every invalid field', () => {
    const form = useForm(emptyContact, contactValidators)

    expect(form.validate()).toBe(false)
    expect(form.errors.value).toEqual({
      name: 'Informe o nome.',
      email: 'Informe o e-mail.',
      phone: 'Informe o telefone.',
    })
  })

  it('clears the error once the field is fixed', () => {
    const form = useForm(emptyContact, contactValidators)
    form.validate()

    form.values.name = 'Marina Duarte'

    expect(form.validateField('name')).toBe(true)
    expect(form.errors.value.name).toBeUndefined()
    expect(form.errors.value.email).toBeDefined()
  })

  it('passes when everything is valid and does not touch the initial values', () => {
    const initial = { name: 'Marina Duarte', email: 'marina@exemplo.com', phone: '11988887777' }
    const form = useForm(initial, contactValidators)

    form.values.name = 'Marina Lima'

    expect(form.validate()).toBe(true)
    expect(form.errors.value).toEqual({})
    expect(initial.name).toBe('Marina Duarte')
  })

  it('shows errors that came from the server, ignoring unknown fields', () => {
    const form = useForm(emptyContact, contactValidators)

    form.applyServerErrors({
      email: 'Já existe um contato com este e-mail na sua agenda.',
      other: 'x',
    })
    expect(form.errors.value).toEqual({
      email: 'Já existe um contato com este e-mail na sua agenda.',
    })

    form.clearError('email')
    expect(form.errors.value).toEqual({})
  })
})

describe('useDebouncedRef', () => {
  beforeEach(() => vi.useFakeTimers())
  afterEach(() => vi.useRealTimers())

  it('only follows the source after it settles', async () => {
    const source = ref('')
    const scope = effectScope()
    const debounced = scope.run(() => useDebouncedRef(source, 300))!

    source.value = 'm'
    await nextTick()
    vi.advanceTimersByTime(200)
    source.value = 'marina'
    await nextTick()
    vi.advanceTimersByTime(200)
    expect(debounced.value).toBe('')

    vi.advanceTimersByTime(100)
    expect(debounced.value).toBe('marina')
  })

  it('drops the pending update when its scope is disposed', async () => {
    const source = ref('')
    const scope = effectScope()
    const debounced = scope.run(() => useDebouncedRef(source, 300))!

    source.value = 'marina'
    await nextTick()
    scope.stop()
    vi.advanceTimersByTime(300)

    expect(debounced.value).toBe('')
  })
})

describe('useMediaQuery', () => {
  it('follows the media query', () => {
    let notify: (event: MediaQueryListEvent) => void = () => {}
    const removeEventListener = vi.fn()

    vi.spyOn(window, 'matchMedia').mockReturnValue({
      matches: true,
      addEventListener: (_: string, listener: (event: MediaQueryListEvent) => void) =>
        (notify = listener),
      removeEventListener,
    } as unknown as MediaQueryList)

    const scope = effectScope()
    const isCompact = scope.run(() => useMediaQuery('(max-width: 760px)'))!
    expect(isCompact.value).toBe(true)

    notify({ matches: false } as MediaQueryListEvent)
    expect(isCompact.value).toBe(false)

    scope.stop()
    expect(removeEventListener).toHaveBeenCalled()
  })
})
