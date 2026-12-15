import { describe, expect, it } from 'vitest'

import { formatPhone, isMobile, normalizePhone, validatePhone } from './phone'

describe('normalizePhone', () => {
  it.each([
    ['(11) 98888-7777', '11988887777'],
    ['+55 11 98888-7777', '11988887777'],
    ['5531 3245 6677', '3132456677'],
    ['(55) 99876-5432', '55998765432'],
    ['abc', ''],
  ])('keeps only the national digits of %s', (input, expected) => {
    expect(normalizePhone(input)).toBe(expected)
  })

  it('ignores digits beyond a mobile number', () => {
    expect(normalizePhone('119888877779999')).toBe('11988887777')
  })
})

describe('formatPhone', () => {
  it.each([
    ['', ''],
    ['1', '(1'],
    ['11', '(11'],
    ['119', '(11) 9'],
    ['113245', '(11) 3245'],
    ['1132456', '(11) 3245-6'],
    ['3132456677', '(31) 3245-6677'],
    ['11988887777', '(11) 98888-7777'],
  ])('formats %s as %s', (input, expected) => {
    expect(formatPhone(input)).toBe(expected)
  })
})

describe('isMobile', () => {
  it('tells mobile numbers from landlines', () => {
    expect(isMobile('11988887777')).toBe(true)
    expect(isMobile('3132456677')).toBe(false)
  })
})

describe('validatePhone', () => {
  it.each(['(11) 98888-7777', '(31) 3245-6677', '+55 (48) 99112-7365'])('accepts %s', (phone) => {
    expect(validatePhone(phone)).toBeNull()
  })

  it('requires a value', () => {
    expect(validatePhone('  ')).toBe('Informe o telefone.')
  })

  it.each(['98888-7777', '(11) 88888-7777', '(11) 9245-6677', '(11) 1245-6677'])(
    'rejects %s as malformed',
    (phone) => {
      expect(validatePhone(phone)).toBe('Informe um telefone válido com DDD, fixo ou celular.')
    },
  )

  it.each(['(10) 98888-7777', '(23) 3245-6677'])('rejects the unknown area code of %s', (phone) => {
    expect(validatePhone(phone)).toBe('O DDD informado não existe.')
  })
})
