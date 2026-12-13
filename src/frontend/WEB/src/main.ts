import { createApp } from 'vue'
import PrimeVue from 'primevue/config'
import Aura from '@primevue/themes/aura' // Tema moderno do PrimeVue
import './assets/index.css'
import App from './App.vue'
import router from './router'
import ToastService from 'primevue/toastservice'

const app = createApp(App)

// Configura o PrimeVue usando o tema Aura
app.use(PrimeVue, {
  theme: {
    preset: Aura,
    options: {
      // 🚀 ISSO AQUI É O SEGREDO: Força o PrimeVue a NUNCA usar o modo escuro!
      darkModeSelector: '.dark',
    },
  },
})

app.use(router)
app.use(ToastService)

app.mount('#app')
