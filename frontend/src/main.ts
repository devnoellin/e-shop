import { createApp } from 'vue'
import { createPinia } from 'pinia'
import App from './App.vue'
import { i18n } from '@/core/i18n'
import { router } from '@/core/router'
import { useToast } from '@/core/toast/toastService'
import { useCartAction } from '@/modules/cart/useCartAction'
import { useMemberSessionAction } from '@/modules/member/session/useMemberSessionAction'
import './styles/main.css'

const app = createApp(App)

app.config.errorHandler = () => {
  useToast().error(i18n.global.t('common.unexpectedRuntime'))
}

window.addEventListener('unhandledrejection', () => {
  useToast().error(i18n.global.t('common.unexpectedRuntime'))
})

app.use(createPinia())
void useMemberSessionAction().hydrateSession()
useCartAction().hydrateGuestCart()
app.use(router)
app.use(i18n)
app.mount('#app')
