export type Validator = (value: string) => string | null

const NAME_MIN_LENGTH = 2
const NAME_MAX_LENGTH = 120
const EMAIL_MAX_LENGTH = 254
const PASSWORD_MIN_LENGTH = 8
const PASSWORD_MAX_LENGTH = 128

const EMAIL_PATTERN =
  /^[a-z0-9_%+-]+(?:\.[a-z0-9_%+-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z]{2,}$/i

export function validateName(value: string): string | null {
  const name = value.trim().replace(/\s+/g, ' ')

  if (!name) {
    return 'Informe o nome.'
  }

  if (name.length < NAME_MIN_LENGTH || name.length > NAME_MAX_LENGTH) {
    return `O nome deve ter entre ${NAME_MIN_LENGTH} e ${NAME_MAX_LENGTH} caracteres.`
  }

  return /\p{L}/u.test(name) ? null : 'Informe um nome válido.'
}

export function validateEmail(value: string): string | null {
  const email = value.trim()

  if (!email) {
    return 'Informe o e-mail.'
  }

  if (email.length > EMAIL_MAX_LENGTH) {
    return `O e-mail deve ter no máximo ${EMAIL_MAX_LENGTH} caracteres.`
  }

  return EMAIL_PATTERN.test(email) ? null : 'Informe um e-mail válido.'
}

export function validatePassword(value: string): string | null {
  if (!value) {
    return 'Informe a senha.'
  }

  if (value.length < PASSWORD_MIN_LENGTH || value.length > PASSWORD_MAX_LENGTH) {
    return `A senha deve ter entre ${PASSWORD_MIN_LENGTH} e ${PASSWORD_MAX_LENGTH} caracteres.`
  }

  return /\p{L}/u.test(value) && /\d/.test(value) ? null : 'A senha deve conter letras e números.'
}

export function required(message: string): Validator {
  return (value) => (value.trim() ? null : message)
}
