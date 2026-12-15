import type { ContactInput } from '@/types/contact'

import { normalizePhone, validatePhone } from './phone'
import { validateEmail, validateName, type Validator } from './validation'

export const contactValidators: Record<keyof ContactInput, Validator> = {
  name: validateName,
  email: validateEmail,
  phone: validatePhone,
}

export function toContactInput(values: ContactInput): ContactInput {
  return {
    name: values.name.trim().replace(/\s+/g, ' '),
    email: values.email.trim().toLowerCase(),
    phone: normalizePhone(values.phone),
  }
}
