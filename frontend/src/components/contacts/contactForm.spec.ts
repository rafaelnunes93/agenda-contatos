import { flushPromises, mount, type VueWrapper } from '@vue/test-utils'
import { beforeEach, describe, expect, it, vi } from 'vitest'

import { ApiError } from '@/services/apiError'
import { contactService } from '@/services/contactService'
import { aContact } from '@/test/fixtures'
import { alerts, buttonNamed } from '@/test/helpers'

import ContactForm from './ContactForm.vue'
import ContactFormDialog from './ContactFormDialog.vue'

const toast = { add: vi.fn() }

vi.mock('primevue/usetoast', () => ({ useToast: () => toast }))
vi.mock('@/services/contactService', () => ({
  contactService: { create: vi.fn(), update: vi.fn() },
}))

async function fillAndSubmit(
  wrapper: VueWrapper,
  values: { name: string; email: string; phone: string },
) {
  await wrapper.find('#contact-name').setValue(values.name)
  await wrapper.find('#contact-email').setValue(values.email)
  await wrapper.find('#contact-phone').setValue(values.phone)
  await flushPromises()
  await wrapper.find('form').trigger('submit')
  await flushPromises()
}

const marina = { name: '  Marina   Duarte ', email: 'Marina@Exemplo.com', phone: '(11) 98888-7777' }

describe('ContactForm', () => {
  it('blocks the submission and points out every invalid field', async () => {
    const wrapper = mount(ContactForm)

    await wrapper.find('form').trigger('submit')

    expect(alerts(wrapper)).toEqual(['Informe o nome.', 'Informe o e-mail.', 'Informe o telefone.'])
    expect(wrapper.emitted('submit')).toBeUndefined()
  })

  it('submits the normalized contact', async () => {
    const wrapper = mount(ContactForm)

    await fillAndSubmit(wrapper, marina)

    expect(wrapper.emitted('submit')).toEqual([
      [{ name: 'Marina Duarte', email: 'marina@exemplo.com', phone: '11988887777' }],
    ])
  })

  it('validates a field when the user leaves it and forgives when they type again', async () => {
    const wrapper = mount(ContactForm)
    const email = wrapper.find('#contact-email')

    await email.setValue('marina@')
    await email.trigger('blur')
    expect(alerts(wrapper)).toEqual(['Informe um e-mail válido.'])
    expect(email.attributes('aria-describedby')).toBe('contact-email-error')

    await email.setValue('marina@exemplo.com')
    expect(alerts(wrapper)).toEqual([])
  })

  it('starts with the data of the contact being edited', () => {
    const wrapper = mount(ContactForm, { props: { contact: aContact() } })

    expect(wrapper.find<HTMLInputElement>('#contact-name').element.value).toBe('Marina Duarte')
    expect(wrapper.find<HTMLInputElement>('#contact-email').element.value).toBe(
      'marina@exemplo.com',
    )
    expect(wrapper.find<HTMLInputElement>('#contact-phone').element.value).toBe('(11) 98888-7777')
    expect(buttonNamed(wrapper, 'Salvar alterações').exists()).toBe(true)
  })

  it('shows the errors returned by the server next to the fields', async () => {
    const wrapper = mount(ContactForm, { props: { contact: aContact() } })

    await wrapper.setProps({
      serverErrors: { email: 'Já existe um contato com este e-mail na sua agenda.' },
    })

    expect(alerts(wrapper)).toEqual(['Já existe um contato com este e-mail na sua agenda.'])
  })

  it('locks the actions while saving and lets the user give up otherwise', async () => {
    const wrapper = mount(ContactForm, { props: { saving: true } })
    expect(buttonNamed(wrapper, 'Cancelar').attributes('disabled')).toBeDefined()

    await wrapper.setProps({ saving: false })
    await buttonNamed(wrapper, 'Cancelar').trigger('click')

    expect(wrapper.emitted('cancel')).toHaveLength(1)
  })
})

describe('ContactFormDialog', () => {
  const Dialog = {
    props: ['visible', 'header'],
    template: '<section v-if="visible"><h2>{{ header }}</h2><slot /></section>',
  }

  function mountDialog(contact = null as ReturnType<typeof aContact> | null) {
    const wrapper = mount(ContactFormDialog, {
      props: {
        visible: true,
        contact,
        'onUpdate:visible': (value: boolean) => wrapper.setProps({ visible: value }),
      },
      global: { stubs: { Dialog } },
    })

    return wrapper
  }

  beforeEach(() => {
    toast.add.mockReset()
    vi.mocked(contactService.create).mockReset().mockResolvedValue('new-id')
    vi.mocked(contactService.update).mockReset().mockResolvedValue()
  })

  it('creates the contact, closes and tells the page', async () => {
    const wrapper = mountDialog()
    expect(wrapper.find('h2').text()).toBe('Novo contato')

    await fillAndSubmit(wrapper, marina)

    expect(contactService.create).toHaveBeenCalledWith({
      name: 'Marina Duarte',
      email: 'marina@exemplo.com',
      phone: '11988887777',
    })
    expect(wrapper.emitted('saved')).toEqual([['created']])
    expect(wrapper.props('visible')).toBe(false)
  })

  it('updates the contact being edited', async () => {
    const contact = aContact()
    const wrapper = mountDialog(contact)
    expect(wrapper.find('h2').text()).toBe('Editar contato')

    await wrapper.find('#contact-name').setValue('Marina Lima')
    await wrapper.find('form').trigger('submit')
    await flushPromises()

    expect(contactService.update).toHaveBeenCalledWith(contact.id, {
      name: 'Marina Lima',
      email: contact.email,
      phone: contact.phone,
    })
    expect(contactService.create).not.toHaveBeenCalled()
    expect(wrapper.emitted('saved')).toEqual([['updated']])
  })

  it('keeps the form open and flags the e-mail when it is already in the agenda', async () => {
    vi.mocked(contactService.create).mockRejectedValue(
      new ApiError(
        'Já existe um contato com este e-mail na sua agenda.',
        409,
        'Contact.EmailAlreadyInUse',
      ),
    )
    const wrapper = mountDialog()

    await fillAndSubmit(wrapper, marina)

    expect(alerts(wrapper)).toEqual(['Já existe um contato com este e-mail na sua agenda.'])
    expect(wrapper.props('visible')).toBe(true)
    expect(wrapper.emitted('saved')).toBeUndefined()
    expect(toast.add).not.toHaveBeenCalled()
  })

  it('shows the field errors found by the server', async () => {
    vi.mocked(contactService.create).mockRejectedValue(
      new ApiError('Dados inválidos', 400, null, { phone: 'O DDD informado não existe.' }),
    )
    const wrapper = mountDialog()

    await fillAndSubmit(wrapper, marina)

    expect(alerts(wrapper)).toEqual(['O DDD informado não existe.'])
  })

  it('warns with a toast when the failure has nothing to do with the fields', async () => {
    vi.mocked(contactService.create).mockRejectedValue(new ApiError('Servidor fora do ar', 503))
    const wrapper = mountDialog()

    await fillAndSubmit(wrapper, marina)

    expect(toast.add).toHaveBeenCalledWith(
      expect.objectContaining({ severity: 'error', detail: 'Servidor fora do ar' }),
    )
    expect(wrapper.props('visible')).toBe(true)
  })
})
