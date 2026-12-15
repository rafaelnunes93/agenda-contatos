import { mount } from '@vue/test-utils'
import Select from 'primevue/select'
import { describe, expect, it } from 'vitest'

import { aContact } from '@/test/fixtures'
import { buttonNamed } from '@/test/helpers'
import type { ContactSort } from '@/types/contact'

import ContactCardList from './ContactCardList.vue'
import ContactListSkeleton from './ContactListSkeleton.vue'
import ContactPhone from './ContactPhone.vue'
import ContactsToolbar from './ContactsToolbar.vue'
import ContactTable from './ContactTable.vue'

const marina = aContact()
const camila = aContact({
  id: 'camila-id',
  name: 'Camila Nogueira',
  email: 'camila@exemplo.com',
  phone: '3132456677',
})
const byName: ContactSort = { sortBy: 'name', sortDirection: 'asc' }

describe('ContactTable', () => {
  function mountTable(sort = byName) {
    return mount(ContactTable, { props: { contacts: [marina, camila], sort } })
  }

  it('lists each contact with formatted data', () => {
    const rows = mountTable().findAll('tbody tr')

    expect(rows).toHaveLength(2)
    expect(rows[0].text()).toContain('Marina Duarte')
    expect(rows[0].text()).toContain('(11) 98888-7777')
    expect(rows[0].text()).toContain('10 mar 2026')
    expect(rows[0].find('a[href="mailto:marina@exemplo.com"]').exists()).toBe(true)
    expect(rows[1].find('a[href="tel:+553132456677"]').text()).toContain('(31) 3245-6677')
  })

  it('asks to edit or remove the contact of the clicked row', async () => {
    const wrapper = mountTable()

    await buttonNamed(wrapper, 'Editar Camila Nogueira').trigger('click')
    await buttonNamed(wrapper, 'Excluir Marina Duarte').trigger('click')

    expect(wrapper.emitted('edit')).toEqual([[camila]])
    expect(wrapper.emitted('remove')).toEqual([[marina]])
  })

  it.each([
    ['another column', 'E-mail', { sortBy: 'email', sortDirection: 'asc' }],
    ['the column already sorted', 'Nome', { sortBy: 'name', sortDirection: 'desc' }],
  ])('asks for a new sort order when the header of %s is clicked', async (_, header, expected) => {
    const wrapper = mountTable()

    await wrapper
      .findAll('th')
      .find((cell) => cell.text() === header)!
      .trigger('click')

    expect(wrapper.emitted('sort')).toEqual([[expected]])
  })
})

describe('ContactCardList', () => {
  it('shows one card per contact and forwards its actions', async () => {
    const wrapper = mount(ContactCardList, { props: { contacts: [marina, camila] } })

    expect(wrapper.findAll('li')).toHaveLength(2)
    expect(wrapper.find('h3').text()).toBe('Marina Duarte')

    await buttonNamed(wrapper, 'Editar Marina Duarte').trigger('click')
    await buttonNamed(wrapper, 'Excluir Camila Nogueira').trigger('click')

    expect(wrapper.emitted('edit')).toEqual([[marina]])
    expect(wrapper.emitted('remove')).toEqual([[camila]])
  })

  it('signals when it is refreshing', () => {
    const wrapper = mount(ContactCardList, { props: { contacts: [marina], loading: true } })

    expect(wrapper.find('ul').attributes('aria-busy')).toBe('true')
  })
})

describe('ContactsToolbar', () => {
  function mountToolbar(props: { search?: string; showSort?: boolean } = {}) {
    const wrapper = mount(ContactsToolbar, {
      props: {
        search: props.search ?? '',
        sort: byName,
        showSort: props.showSort,
        'onUpdate:search': (value: string) => wrapper.setProps({ search: value }),
      },
    })

    return wrapper
  }

  it('updates the search term as the user types', async () => {
    const wrapper = mountToolbar()

    await wrapper.find('input[type="search"]').setValue('marina')

    expect(wrapper.props('search')).toBe('marina')
  })

  it('offers to clear the search only when there is a term', async () => {
    const wrapper = mountToolbar({ search: 'marina' })

    await buttonNamed(wrapper, 'Limpar busca').trigger('click')

    expect(wrapper.props('search')).toBe('')
    expect(wrapper.find('[aria-label="Limpar busca"]').exists()).toBe(false)
  })

  it('shows the sort select only on compact layouts', () => {
    expect(mountToolbar().findComponent(Select).exists()).toBe(false)
    expect(mountToolbar({ showSort: true }).findComponent(Select).props('modelValue')).toBe(
      'name:asc',
    )
  })

  it('translates the chosen option into a sort order', () => {
    const wrapper = mountToolbar({ showSort: true })

    wrapper.findComponent(Select).vm.$emit('update:modelValue', 'createdAt:desc')

    expect(wrapper.emitted('sort')).toEqual([[{ sortBy: 'createdAt', sortDirection: 'desc' }]])
  })
})

describe('alphabetical index', () => {
  const caio = aContact({ id: 'caio-id', name: 'Caio Brandão', email: 'caio@exemplo.com' })

  it('marks in the table only the first contact of each letter', () => {
    const wrapper = mount(ContactTable, {
      props: { contacts: [caio, camila, marina], sort: byName },
    })

    expect(wrapper.findAll('.contact-table__letter').map((letter) => letter.text())).toEqual([
      'C',
      'M',
    ])
  })

  it('marks the same letters in the card list', () => {
    const wrapper = mount(ContactCardList, { props: { contacts: [caio, camila, marina] } })

    expect(wrapper.findAll('.contact-card__index').map((letter) => letter.text())).toEqual([
      'C',
      '',
      'M',
    ])
  })
})

describe('ContactPhone', () => {
  it.each([
    ['11988887777', 'Celular', '(11) 98888-7777'],
    ['3132456677', 'Telefone fixo', '(31) 3245-6677'],
  ])('links %s as %s', (phone, kind, formatted) => {
    const link = mount(ContactPhone, { props: { phone } }).find('a')

    expect(link.attributes('href')).toBe(`tel:+55${phone}`)
    expect(link.attributes('title')).toBe(kind)
    expect(link.text()).toContain(formatted)
  })
})

describe('ContactListSkeleton', () => {
  it('renders the requested number of placeholder rows', () => {
    const wrapper = mount(ContactListSkeleton, { props: { rows: 3 } })

    expect(wrapper.findAll('.list-skeleton__row')).toHaveLength(3)
    expect(wrapper.attributes('aria-busy')).toBe('true')
  })
})
