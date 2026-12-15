import { describe, expect, it } from 'vitest'

import { required, validateEmail, validateName, validatePassword } from './validation'

describe('validateName', () => {
  it.each(['Ana', '  João   da Silva ', "D'Ávila & Filhos 2"])('accepts %s', (name) => {
    expect(validateName(name)).toBeNull()
  })

  it.each([
    ['', 'Informe o nome.'],
    ['   ', 'Informe o nome.'],
    ['A', 'O nome deve ter entre 2 e 120 caracteres.'],
    ['a'.repeat(121), 'O nome deve ter entre 2 e 120 caracteres.'],
    ['12345', 'Informe um nome válido.'],
  ])('rejects "%s"', (name, message) => {
    expect(validateName(name)).toBe(message)
  })
})

describe('validateEmail', () => {
  it.each(['ana@exemplo.com', ' Ana.Souza@Exemplo.COM.BR ', 'ana+agenda@sub.exemplo.io'])(
    'accepts %s',
    (email) => {
      expect(validateEmail(email)).toBeNull()
    },
  )

  it.each([
    'ana',
    'ana@',
    '@exemplo.com',
    'ana@exemplo',
    'ana..souza@exemplo.com',
    'ana souza@exemplo.com',
  ])('rejects %s', (email) => {
    expect(validateEmail(email)).toBe('Informe um e-mail válido.')
  })

  it('requires a value', () => {
    expect(validateEmail('')).toBe('Informe o e-mail.')
  })

  it('limits the length', () => {
    expect(validateEmail(`${'a'.repeat(250)}@exemplo.com`)).toBe(
      'O e-mail deve ter no máximo 254 caracteres.',
    )
  })
})

describe('validatePassword', () => {
  it('accepts letters and numbers with 8+ characters', () => {
    expect(validatePassword('Senha@123')).toBeNull()
  })

  it.each([
    ['', 'Informe a senha.'],
    ['abc123', 'A senha deve ter entre 8 e 128 caracteres.'],
    ['somenteletras', 'A senha deve conter letras e números.'],
    ['1234567890', 'A senha deve conter letras e números.'],
  ])('rejects "%s"', (password, message) => {
    expect(validatePassword(password)).toBe(message)
  })
})

describe('required', () => {
  it('returns the message only for blank values', () => {
    const validate = required('Informe a senha.')

    expect(validate(' ')).toBe('Informe a senha.')
    expect(validate('x')).toBeNull()
  })
})
