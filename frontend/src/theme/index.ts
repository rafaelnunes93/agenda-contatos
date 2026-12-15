import { definePreset } from '@primeuix/themes'
import Aura from '@primeuix/themes/aura'
import {
  defaultOptions,
  type PrimeVueConfiguration,
  type PrimeVueLocaleOptions,
} from 'primevue/config'

const AgendaPreset = definePreset(Aura, {
  semantic: {
    primary: {
      50: '#eef2fd',
      100: '#dbe3fb',
      200: '#b9c8f6',
      300: '#8fa5ee',
      400: '#6480e2',
      500: '#4160d4',
      600: '#2743c0',
      700: '#1f369f',
      800: '#1b2f8c',
      900: '#172770',
      950: '#0e1846',
    },
    colorScheme: {
      light: {
        primary: {
          color: '{primary.600}',
          contrastColor: '#ffffff',
          hoverColor: '{primary.700}',
          activeColor: '{primary.800}',
        },
        surface: {
          0: '#ffffff',
          50: '#f6f8fb',
          100: '#eef1f6',
          200: '#dfe5ef',
          300: '#c8d1e0',
          400: '#97a2b8',
          500: '#6c7791',
          600: '#505b76',
          700: '#3a4560',
          800: '#252f49',
          900: '#17213b',
          950: '#0d1428',
        },
      },
    },
  },
})

const defaultLocale = defaultOptions.locale as PrimeVueLocaleOptions

export const primeVueOptions: PrimeVueConfiguration = {
  theme: {
    preset: AgendaPreset,
    options: {
      darkModeSelector: '.app-dark',
    },
  },
  locale: {
    ...defaultLocale,
    accept: 'Sim',
    reject: 'Não',
    cancel: 'Cancelar',
    clear: 'Limpar',
    emptyMessage: 'Nenhum resultado',
    emptySearchMessage: 'Nenhum resultado',
    aria: {
      ...defaultLocale.aria,
      close: 'Fechar',
      firstPageLabel: 'Primeira página',
      lastPageLabel: 'Última página',
      nextPageLabel: 'Próxima página',
      prevPageLabel: 'Página anterior',
      pageLabel: 'Página {page}',
      rowsPerPageLabel: 'Contatos por página',
      jumpToPageDropdownLabel: 'Ir para a página',
      jumpToPageInputLabel: 'Ir para a página',
    },
  },
}
