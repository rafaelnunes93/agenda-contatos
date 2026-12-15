import type { DOMWrapper, VueWrapper } from '@vue/test-utils'

export function buttonNamed(wrapper: VueWrapper, name: string): DOMWrapper<HTMLButtonElement> {
  const button = wrapper
    .findAll('button')
    .find((candidate) => candidate.text() === name || candidate.attributes('aria-label') === name)

  if (!button) {
    throw new Error(`Button "${name}" not found`)
  }

  return button as DOMWrapper<HTMLButtonElement>
}

export function alerts(wrapper: VueWrapper): string[] {
  return wrapper.findAll('[role="alert"]').map((alert) => alert.text())
}
