import { describe, expect, it } from 'vitest'

import { initialsOf } from './avatar'
import { toContactInput } from './contact'
import { formatDate } from './date'
import { indexLetterOf, leadingLetters } from './letterIndex'

describe('initialsOf', () => {
  it.each([
    ['Marina Duarte', 'MD'],
    ['João Pedro Lacerda', 'JL'],
    ['álvaro', 'Á'],
    ['  bruno   carvalho ', 'BC'],
    ['', '?'],
  ])('turns "%s" into %s', (name, initials) => {
    expect(initialsOf(name)).toBe(initials)
  })
})

describe('indexLetterOf', () => {
  it.each([
    ['Marina Duarte', 'M'],
    ['álvaro', 'A'],
    ['  Élida', 'E'],
    ['3M do Brasil', '#'],
    ['', '#'],
  ])('files "%s" under %s', (name, letter) => {
    expect(indexLetterOf(name)).toBe(letter)
  })
})

describe('leadingLetters', () => {
  it('shows a letter only where a new one starts', () => {
    expect(leadingLetters(['Ana', 'Álvaro', 'Bruno', 'Camila', 'caio'])).toEqual([
      'A',
      null,
      'B',
      'C',
      null,
    ])
  })
})

describe('formatDate', () => {
  it('shows a short Brazilian date', () => {
    expect(formatDate('2026-03-10T12:00:00Z')).toBe('10 mar 2026')
  })
})

describe('toContactInput', () => {
  it('normalizes what the user typed before sending it', () => {
    expect(
      toContactInput({
        name: '  Marina   Duarte ',
        email: ' Marina@Exemplo.COM ',
        phone: '(11) 98888-7777',
      }),
    ).toEqual({ name: 'Marina Duarte', email: 'marina@exemplo.com', phone: '11988887777' })
  })
})
