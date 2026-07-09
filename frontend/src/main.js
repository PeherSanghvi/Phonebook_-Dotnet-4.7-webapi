import { createApp } from 'vue'
import { createPinia } from 'pinia'
import App from './App.vue'
import router from './router'

import './assets/main.css'

const app = createApp(App)
const pinia = createPinia()

app.use(pinia)
app.use(router)

// Initialize auth state from local/session storage before mounting
import { useAuthStore } from '@/stores/auth'
const authStore = useAuthStore(pinia)

authStore.initAuth().then(() => {
  app.mount('#app')
})