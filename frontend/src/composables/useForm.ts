import { reactive, ref, type Ref } from 'vue'
import type { Validator } from '@/domain/validation'

type FormErrors<T> = Partial<Record<keyof T, string>>

export function useForm<T extends { [K in keyof T]: string }>(
  initialValues: T,
  validators: Record<keyof T, Validator>,
) {
  const values = reactive({ ...initialValues }) as T
  const errors = ref({}) as Ref<FormErrors<T>>
  const fields = Object.keys(validators) as (keyof T)[]

  function setError(field: keyof T, message: string | null): void {
    const next = { ...errors.value }

    if (message) {
      next[field] = message
    } else {
      delete next[field]
    }

    errors.value = next
  }

  function validateField(field: keyof T): boolean {
    const message = validators[field](values[field])
    setError(field, message)

    return message === null
  }

  function validate(): boolean {
    return fields.map(validateField).every(Boolean)
  }

  function clearError(field: keyof T): void {
    setError(field, null)
  }

  function applyServerErrors(serverErrors: Record<string, string>): void {
    for (const field of fields) {
      const message = serverErrors[field as string]

      if (message) {
        setError(field, message)
      }
    }
  }

  return { values, errors, validate, validateField, clearError, applyServerErrors }
}
