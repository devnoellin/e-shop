import { createRouter, createWebHistory, type RouteRecordRaw } from 'vue-router'
import { useMemberSessionAction } from '@/modules/member/session/useMemberSessionAction'
import { useMemberSessionStore } from '@/modules/member/session/useMemberSessionStore'

const CHUNK_RELOAD_GUARD_KEY = 'eshop_chunk_reload_guard'
const CHUNK_LOAD_ERROR_PATTERN =
  /Failed to fetch dynamically imported module|Importing a module script failed|Loading chunk/i

const routes: RouteRecordRaw[] = [
  {
    path: '/',
    component: () => import('@/layouts/StorefrontLayout.vue'),
    children: [
      {
        path: '',
        name: 'StorefrontHome',
        component: () => import('@/modules/storefront/home/StorefrontHomeView.vue'),
      },
      {
        path: 'shop',
        name: 'ProductList',
        component: () => import('@/modules/catalog/list/ProductListView.vue'),
      },
      {
        path: 'products/:slug',
        name: 'ProductDetail',
        component: () => import('@/modules/catalog/detail/ProductDetailView.vue'),
      },
      {
        path: 'offers',
        name: 'PromotionCenter',
        component: () => import('@/modules/promotion/PromotionCenterView.vue'),
      },
      {
        path: 'cart',
        name: 'Cart',
        component: () => import('@/modules/cart/CartView.vue'),
      },
      {
        path: 'checkout',
        name: 'Checkout',
        meta: { requiresAuth: true },
        component: () => import('@/modules/checkout/CheckoutView.vue'),
      },
      {
        path: 'login',
        name: 'Login',
        component: () => import('@/modules/login/LoginView.vue'),
      },
      {
        path: 'register',
        name: 'Register',
        component: () => import('@/modules/register/RegisterView.vue'),
      },
      {
        path: 'member',
        name: 'MemberCenter',
        meta: { requiresAuth: true },
        component: () => import('@/modules/member/center/MemberCenterView.vue'),
      },
    ],
  },
  {
    path: '/admin',
    meta: { requiresAuth: true, requiresAdmin: true },
    component: () => import('@/layouts/AdminLayout.vue'),
    children: [
      {
        path: '',
        name: 'AdminOverview',
        component: () => import('@/modules/admin/overview/AdminOverviewView.vue'),
      },
      {
        path: 'members',
        name: 'AdminMembers',
        component: () => import('@/modules/admin/members/AdminMembersView.vue'),
      },
      {
        path: 'products',
        name: 'AdminProducts',
        component: () => import('@/modules/admin/products/AdminProductsView.vue'),
      },
      {
        path: 'promotions',
        name: 'AdminPromotions',
        component: () => import('@/modules/admin/promotions/AdminPromotionsView.vue'),
      },
      {
        path: 'content',
        name: 'AdminContent',
        component: () => import('@/modules/admin/content/AdminContentView.vue'),
      },
      {
        path: 'orders',
        name: 'AdminOrders',
        component: () => import('@/modules/admin/orders/AdminOrdersView.vue'),
      },
    ],
  },
]

export const router = createRouter({
  history: createWebHistory(),
  routes,
  scrollBehavior(_to, _from, savedPosition) {
    if (savedPosition) {
      return savedPosition
    }

    return { top: 0 }
  },
})

router.beforeEach(async (to) => {
  if (to.meta.requiresAuth || to.meta.requiresAdmin) {
    await useMemberSessionAction().hydrateSession()
    const memberSessionStore = useMemberSessionStore()

    if (to.meta.requiresAuth && !memberSessionStore.isAuthenticated) {
      return { path: '/login', query: { redirect: to.fullPath } }
    }

    if (to.meta.requiresAdmin && !memberSessionStore.isAdmin) {
      return { path: '/member' }
    }
  }

  return true
})

router.afterEach(() => {
  if (typeof sessionStorage !== 'undefined') {
    sessionStorage.removeItem(CHUNK_RELOAD_GUARD_KEY)
  }
})

router.onError((error, to) => {
  const errorMessage = error instanceof Error ? error.message : String(error)

  if (!CHUNK_LOAD_ERROR_PATTERN.test(errorMessage) || typeof sessionStorage === 'undefined') {
    return
  }

  if (sessionStorage.getItem(CHUNK_RELOAD_GUARD_KEY) === '1') {
    return
  }

  sessionStorage.setItem(CHUNK_RELOAD_GUARD_KEY, '1')
  window.location.assign(to.fullPath)
})
