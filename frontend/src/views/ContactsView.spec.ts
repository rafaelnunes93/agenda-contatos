import { flushPromises, mount } from '@vue/test-utils'
import { createPinia, setActivePinia } from 'pinia'
import Menu from 'primevue/menu'
import Paginator from 'primevue/paginator'
import Select from 'primevue/select'
import { createMemoryHistory } from 'vue-router'
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'

import ContactCardList from '@/components/contacts/ContactCardList.vue'
import ContactFormDialog from '@/components/contacts/ContactFormDialog.vue'
import ContactTable from '@/components/contacts/ContactTable.vue'
import { createAppRouter } from '@/router'
import { ApiError } from '@/services/apiError'
import { contactService } from '@/services/contactService'
import { SESSION_STORAGE_KEY } from '@/stores/auth'
import { aContact, aPage, aSession } from '@/test/fixtures'
import { buttonNamed } from '@/test/helpers'

import ContactsView from './ContactsView.vue'

const toast = { add: vi.fn() }
const confirm = { require: vi.fn() }

vi.mock('primevue/usetoast', () => ({ useToast: () => toast }))
vi.mock('primevue/useconfirm', () => ({ useConfirm: () => confirm }))
vi.mock('@/services/contactService', () => ({
  contactService: { search: vi.fn(), remove: vi.fn(), create: vi.fn(), update: vi.fn() },
}))

const marina = aContact()
const camila = aContact({
  id: 'camila-id',
  name: 'Camila Nogueira',
  email: 'camila@exemplo.com',
  phone: '3132456677',
})
const searchMock = vi.mocked(contactService.search)

async function mountView() {
  localStorage.setItem(SESSION_STORAGE_KEY, JSON.stringify(aSession()))

  const pinia = createPinia()
  setActivePinia(pinia)

  const router = createAppRouter(createMemoryHistory())
  await router.push('/')

  const wrapper = mount(ContactsView, {
    global: {
      plugins: [pinia, router],
      stubs: {
        Dialog: { props: ['visible'], template: '<section v-if="visible"><slot /></section>' },
      },
    },
  })

  return { wrapper, router }
}

async function mountLoadedView() {
  const mounted = await mountView()
  await flushPromises()

  return mounted
}

beforeEach(() => {
  toast.add.mockReset()
  confirm.require.mockReset()
  searchMock.mockReset().mockResolvedValue(aPage([camila, marina]))
  vi.mocked(contactService.remove).mockReset().mockResolvedValue()
})

afterEach(() => vi.useRealTimers())

describe('ContactsView', () => {
  it('shows placeholders while loading and then the agenda', async () => {
    const { wrapper } = await mountView()
    expect(wrapper.find('[aria-label="Carregando contatos"]').exists()).toBe(true)

    await flushPromises()

    expect(wrapper.find('[aria-label="Carregando contatos"]').exists()).toBe(false)
    expect(wrapper.findAll('tbody tr')).toHaveLength(2)
    expect(wrapper.text()).toContain('2 contatos na sua agenda')
    expect(wrapper.findComponent(Paginator).exists()).toBe(false)
  })

  it('invites the user to add the first contact when the agenda is empty', async () => {
    searchMock.mockResolvedValue(aPage([]))
    const { wrapper } = await mountLoadedView()

    expect(wrapper.text()).toContain('Sua agenda está vazia')
    expect(wrapper.find('input[type="search"]').exists()).toBe(false)

    await buttonNamed(wrapper, 'Adicionar contato').trigger('click')

    expect(wrapper.findComponent(ContactFormDialog).props()).toMatchObject({
      visible: true,
      contact: null,
    })
  })

  it('searches after the user stops typing and explains when nothing matches', async () => {
    vi.useFakeTimers({ toFake: ['setTimeout', 'clearTimeout'] })
    const { wrapper } = await mountLoadedView()
    searchMock.mockResolvedValue(aPage([]))

    await wrapper.find('input[type="search"]').setValue('zzz')
    vi.advanceTimersByTime(299)
    expect(searchMock).toHaveBeenCalledTimes(1)

    vi.advanceTimersByTime(1)
    await flushPromises()

    expect(searchMock).toHaveBeenLastCalledWith(expect.objectContaining({ search: 'zzz', page: 1 }))
    expect(wrapper.text()).toContain('Nada encontrado para “zzz”')
    expect(wrapper.text()).toContain('0 resultados')

    searchMock.mockResolvedValue(aPage([camila, marina]))
    await buttonNamed(wrapper, 'Limpar busca').trigger('click')
    vi.advanceTimersByTime(300)
    await flushPromises()

    expect(wrapper.findAll('tbody tr')).toHaveLength(2)
  })

  it('lets the user retry when the agenda cannot be loaded', async () => {
    searchMock.mockRejectedValueOnce(new ApiError('Não foi possível falar com o servidor.'))
    const { wrapper } = await mountLoadedView()

    expect(wrapper.text()).toContain('Não deu para carregar seus contatos')
    expect(wrapper.text()).toContain('Não foi possível falar com o servidor.')

    await buttonNamed(wrapper, 'Tentar de novo').trigger('click')
    await flushPromises()

    expect(wrapper.findAll('tbody tr')).toHaveLength(2)
  })

  it('opens the form empty for a new contact and filled for an existing one', async () => {
    const { wrapper } = await mountLoadedView()
    const dialog = wrapper.findComponent(ContactFormDialog)

    await buttonNamed(wrapper, 'Novo contato').trigger('click')
    expect(dialog.props()).toMatchObject({ visible: true, contact: null })

    await buttonNamed(wrapper, 'Cancelar').trigger('click')
    expect(dialog.props('visible')).toBe(false)

    await buttonNamed(wrapper, 'Editar Marina Duarte').trigger('click')
    expect(dialog.props()).toMatchObject({ visible: true, contact: marina })
  })

  it('refreshes the agenda and confirms after saving', async () => {
    const { wrapper } = await mountLoadedView()

    wrapper.findComponent(ContactFormDialog).vm.$emit('saved', 'created')
    await flushPromises()

    expect(toast.add).toHaveBeenCalledWith(
      expect.objectContaining({ severity: 'success', summary: 'Contato adicionado' }),
    )
    expect(searchMock).toHaveBeenCalledTimes(2)
  })

  it('removes a contact only after the user confirms', async () => {
    const { wrapper } = await mountLoadedView()

    await buttonNamed(wrapper, 'Excluir Marina Duarte').trigger('click')

    const confirmation = confirm.require.mock.calls[0][0]
    expect(confirmation.message).toContain('Marina Duarte')
    expect(contactService.remove).not.toHaveBeenCalled()

    searchMock.mockResolvedValue(aPage([camila]))
    await confirmation.accept()
    await flushPromises()

    expect(contactService.remove).toHaveBeenCalledWith(marina.id)
    expect(toast.add).toHaveBeenCalledWith(expect.objectContaining({ summary: 'Contato excluído' }))
    expect(wrapper.findAll('tbody tr')).toHaveLength(1)
    expect(wrapper.text()).toContain('1 contato na sua agenda')
  })

  it('keeps the contact and warns when the removal fails', async () => {
    vi.mocked(contactService.remove).mockRejectedValue(new ApiError('Contato não encontrado.', 404))
    const { wrapper } = await mountLoadedView()

    await buttonNamed(wrapper, 'Excluir Marina Duarte').trigger('click')
    await confirm.require.mock.calls[0][0].accept()
    await flushPromises()

    expect(toast.add).toHaveBeenCalledWith(
      expect.objectContaining({ severity: 'error', detail: 'Contato não encontrado.' }),
    )
    expect(wrapper.findAll('tbody tr')).toHaveLength(2)
  })

  it('pages and sorts through the server', async () => {
    searchMock.mockResolvedValue(aPage([camila, marina], { totalItems: 25, totalPages: 3 }))
    const { wrapper } = await mountLoadedView()

    wrapper
      .findComponent(Paginator)
      .vm.$emit('page', { page: 1, rows: 10, first: 10, pageCount: 3 })
    await flushPromises()
    expect(searchMock).toHaveBeenLastCalledWith(expect.objectContaining({ page: 2, pageSize: 10 }))

    wrapper.findComponent(ContactTable).vm.$emit('sort', { sortBy: 'email', sortDirection: 'desc' })
    await flushPromises()
    expect(searchMock).toHaveBeenLastCalledWith(
      expect.objectContaining({ page: 1, sortBy: 'email', sortDirection: 'desc' }),
    )
  })

  it('switches to cards with a sort select on small screens', async () => {
    vi.spyOn(window, 'matchMedia').mockReturnValue({
      matches: true,
      addEventListener: vi.fn(),
      removeEventListener: vi.fn(),
    } as unknown as MediaQueryList)

    const { wrapper } = await mountLoadedView()

    expect(wrapper.findComponent(ContactCardList).exists()).toBe(true)
    expect(wrapper.findComponent(ContactTable).exists()).toBe(false)
    expect(wrapper.findComponent(Select).exists()).toBe(true)
  })

  it('shows who is signed in and signs out from the menu', async () => {
    const { wrapper, router } = await mountLoadedView()
    expect(wrapper.find('.user-menu__name').text()).toBe('Rafael')

    await wrapper.findComponent(Menu).props('model')![0].command!({} as never)
    await flushPromises()

    expect(localStorage.getItem(SESSION_STORAGE_KEY)).toBeNull()
    expect(router.currentRoute.value.name).toBe('login')
  })
})
