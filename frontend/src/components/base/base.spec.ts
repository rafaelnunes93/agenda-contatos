import { flushPromises, mount } from '@vue/test-utils'
import { describe, expect, it } from 'vitest'
import { h } from 'vue'

import EmptyState from './EmptyState.vue'
import FormField from './FormField.vue'
import InitialsAvatar from './InitialsAvatar.vue'
import PhoneInput from './PhoneInput.vue'

function mountPhoneInput(modelValue = '') {
  const wrapper = mount(PhoneInput, {
    props: {
      modelValue,
      'onUpdate:modelValue': (value: string) => wrapper.setProps({ modelValue: value }),
    },
  })

  return wrapper
}

describe('PhoneInput', () => {
  it('masks the number while the model keeps only digits', async () => {
    const wrapper = mountPhoneInput()
    const input = wrapper.find('input')

    await input.setValue('11988887777')
    await flushPromises()

    expect(input.element.value).toBe('(11) 98888-7777')
    expect(wrapper.props('modelValue')).toBe('11988887777')
  })

  it('shows an existing number already formatted', () => {
    expect(mountPhoneInput('3132456677').find('input').element.value).toBe('(31) 3245-6677')
  })

  it('throws away anything that is not a digit', async () => {
    const wrapper = mountPhoneInput('119')
    const input = wrapper.find('input')

    await input.setValue('(11) 9a')
    await flushPromises()

    expect(input.element.value).toBe('(11) 9')
    expect(wrapper.props('modelValue')).toBe('119')
  })

  it('restores the mask when the user deletes a separator', async () => {
    const wrapper = mountPhoneInput('11988887777')
    const input = wrapper.find('input')

    await input.setValue('(11) 988887777')
    await flushPromises()

    expect(input.element.value).toBe('(11) 98888-7777')
  })

  it('accepts a pasted number with country code', async () => {
    const wrapper = mountPhoneInput()

    await wrapper.find('input').setValue('+55 (31) 3245-6677')
    await flushPromises()

    expect(wrapper.props('modelValue')).toBe('3132456677')
  })

  it('follows changes made from outside', async () => {
    const wrapper = mountPhoneInput('11988887777')

    await wrapper.setProps({ modelValue: '' })

    expect(wrapper.find('input').element.value).toBe('')
  })
})

describe('FormField', () => {
  const slots = {
    default: (attrs: Record<string, unknown>) =>
      h('input', { id: attrs.id, 'aria-describedby': attrs['aria-describedby'] }),
  }

  it('ties the label and the hint to the input', () => {
    const wrapper = mount(FormField, {
      props: { label: 'Telefone', inputId: 'phone', hint: 'Com DDD.' },
      slots,
    })

    expect(wrapper.find('label').attributes('for')).toBe('phone')
    expect(wrapper.find('input').attributes('aria-describedby')).toBe('phone-hint')
    expect(wrapper.find('#phone-hint').text()).toBe('Com DDD.')
    expect(wrapper.find('[role="alert"]').exists()).toBe(false)
  })

  it('announces the error in place of the hint', () => {
    const wrapper = mount(FormField, {
      props: {
        label: 'Telefone',
        inputId: 'phone',
        hint: 'Com DDD.',
        error: 'Informe o telefone.',
      },
      slots,
    })

    expect(wrapper.find('[role="alert"]').text()).toBe('Informe o telefone.')
    expect(wrapper.find('input').attributes('aria-describedby')).toBe('phone-error')
    expect(wrapper.text()).not.toContain('Com DDD.')
  })
})

describe('EmptyState', () => {
  it('shows the message and the action', () => {
    const wrapper = mount(EmptyState, {
      props: { icon: 'pi pi-search', title: 'Nada encontrado', description: 'Tente outro termo.' },
      slots: { default: '<button>Limpar busca</button>' },
    })

    expect(wrapper.find('h2').text()).toBe('Nada encontrado')
    expect(wrapper.text()).toContain('Tente outro termo.')
    expect(wrapper.find('button').text()).toBe('Limpar busca')
  })

  it('leaves out what was not provided', () => {
    const wrapper = mount(EmptyState, { props: { icon: 'pi pi-search', title: 'Nada encontrado' } })

    expect(wrapper.find('p').exists()).toBe(false)
    expect(wrapper.find('.empty-state__actions').exists()).toBe(false)
  })
})

describe('InitialsAvatar', () => {
  it('shows the first and last initials', () => {
    expect(mount(InitialsAvatar, { props: { name: 'João Pedro Lacerda' } }).text()).toBe('JL')
  })
})
