import '@fontsource-variable/archivo/wdth.css'
import 'primeicons/primeicons.css'
import './styles/main.css'

import { createPinia } from 'pinia'
import PrimeVue from 'primevue/config'
import ConfirmationService from 'primevue/confirmationservice'
import ToastService from 'primevue/toastservice'
import { createApp } from 'vue'

import App from './App.vue'
import { createAppRouter } from './router'
import { bindSession } from './services/http'
import { useAuthStore } from './stores/auth'
import { primeVueOptions } from './theme'

const app = createApp(App)
const router = createAppRouter()

app.use(createPinia())

const auth = useAuthStore()

bindSession({
  getToken: () => auth.token,
  onExpired: () => {
    auth.logout()
    void router.replace({ name: 'login', query: { expired: '1' } })
  },
})

app.use(router).use(PrimeVue, primeVueOptions).use(ToastService).use(ConfirmationService)

app.mount('#app')
