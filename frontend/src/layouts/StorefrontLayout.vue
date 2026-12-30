<script setup lang="ts">
import { Globe, Menu, Search, ShieldCheck, ShoppingBag, User, X } from 'lucide-vue-next'
import { useI18n } from 'vue-i18n'
import AnnouncementMarquee from '@/components/banner/AnnouncementMarquee.vue'
import UiButton from '@/components/button/UiButton.vue'
import UiModal from '@/components/dialog/UiModal.vue'
import { useStorefrontLayout } from '@/layouts/useStorefrontLayout'
import CartDrawer from '@/modules/cart/CartDrawer.vue'
import { useCartAction } from '@/modules/cart/useCartAction'
import { useCartStore } from '@/modules/cart/useCartStore'
import { useMemberSessionStore } from '@/modules/member/session/useMemberSessionStore'
import { useStorefrontAction } from '@/modules/storefront/home/useStorefrontAction'
import { useStorefrontStore } from '@/modules/storefront/home/useStorefrontStore'
import InstantSearchBar from '@/modules/storefront/search/InstantSearchBar.vue'
import { useSearchAction } from '@/modules/storefront/search/useSearchAction'
import { useSearchStore } from '@/modules/storefront/search/useSearchStore'

const { t } = useI18n()
const storefrontStore = useStorefrontStore()
const storefrontAction = useStorefrontAction()
const searchStore = useSearchStore()
const searchAction = useSearchAction()
const memberSessionStore = useMemberSessionStore()
const cartStore = useCartStore()
const cartAction = useCartAction()
const {
  isPreviewMode,
  isPreviewNoticeOpen,
  dismissPreviewNotice,
  toggleLocale,
  navigateToMarquee,
  bindStorefrontLayoutLifecycle,
} = useStorefrontLayout()

bindStorefrontLayoutLifecycle()
</script>

<template>
  <div class="flex min-h-screen flex-col bg-surface-base text-content-primary">
    <!-- Top Charcoal Marquee -->
    <AnnouncementMarquee :items="storefrontStore.marquees" @select="navigateToMarquee" />

    <!-- Hairline-Bordered Architectural Header -->
    <header class="sticky top-0 z-40 border-b border-line bg-surface-card/95 backdrop-blur-sm">
      <div class="mx-auto flex h-16 max-w-[1440px] items-center justify-between px-5 lg:px-10">
        <div class="flex items-center gap-4">
          <button
            type="button"
            class="p-1 text-content-primary md:hidden"
            aria-label="Toggle Menu"
            @click="storefrontAction.toggleMobileMenu"
          >
            <X v-if="storefrontStore.uiState.isMobileMenuOpen" class="h-5 w-5" />
            <Menu v-else class="h-5 w-5" />
          </button>

          <RouterLink
            to="/"
            class="whitespace-nowrap text-base font-medium tracking-[0.28em] text-content-primary transition-opacity hover:opacity-75"
          >
            {{ t('brand.name') }}
          </RouterLink>

          <span
            v-if="isPreviewMode"
            class="hidden shrink-0 items-center rounded-full border border-line bg-surface-elevated px-2.5 py-0.5 text-[10px] font-medium tracking-[0.12em] text-content-secondary sm:inline-flex"
          >
            {{ t('common.previewBadge') }}
          </span>
        </div>

        <nav class="hidden items-center gap-8 md:flex">
          <RouterLink
            to="/shop"
            class="text-xs font-medium tracking-[0.14em] text-content-secondary transition-colors hover:text-content-primary"
            active-class="text-content-primary underline underline-offset-8"
          >
            {{ t('nav.shop') }}
          </RouterLink>
          <RouterLink
            to="/shop?category=living"
            class="text-xs font-medium tracking-[0.14em] text-content-secondary transition-colors hover:text-content-primary"
          >
            {{ t('nav.collections') }}
          </RouterLink>
          <RouterLink
            to="/offers"
            class="text-xs font-medium tracking-[0.14em] text-content-secondary transition-colors hover:text-content-primary"
            active-class="text-content-primary underline underline-offset-8"
          >
            {{ t('nav.offers') }}
          </RouterLink>
          <RouterLink
            :to="memberSessionStore.isAuthenticated ? '/member' : '/login'"
            class="text-xs font-medium tracking-[0.14em] text-content-secondary transition-colors hover:text-content-primary"
            active-class="text-content-primary underline underline-offset-8"
          >
            {{ t('nav.member') }}
          </RouterLink>
          <RouterLink
            v-if="memberSessionStore.isAdmin"
            to="/admin"
            class="inline-flex items-center gap-1 text-xs font-medium tracking-[0.14em] text-accent transition-opacity hover:opacity-80"
          >
            <ShieldCheck class="h-3.5 w-3.5" />
            <span>{{ t('nav.admin') }}</span>
          </RouterLink>
        </nav>

        <div class="flex items-center gap-3 sm:gap-4">
          <button
            type="button"
            class="p-1.5 text-content-primary transition-colors hover:text-accent"
            aria-label="Search"
            @click="searchAction.toggleSearch"
          >
            <Search class="h-[18px] w-[18px] stroke-[1.6]" />
          </button>

          <button
            type="button"
            class="inline-flex items-center gap-1 px-1.5 py-1 text-[11px] font-medium tracking-[0.1em] text-content-secondary transition-colors hover:text-content-primary"
            @click="toggleLocale"
          >
            <Globe class="h-3.5 w-3.5 stroke-[1.6]" />
            <span>{{ t('common.switchLang') }}</span>
          </button>

          <RouterLink
            :to="memberSessionStore.isAuthenticated ? '/member' : '/login'"
            class="p-1.5 text-content-primary transition-colors hover:text-accent"
            :aria-label="t('nav.member')"
          >
            <User class="h-[18px] w-[18px] stroke-[1.6]" />
          </RouterLink>

          <button
            type="button"
            class="relative p-1.5 text-content-primary transition-colors hover:text-accent"
            :aria-label="t('nav.cart')"
            @click="cartAction.openDrawer()"
          >
            <ShoppingBag class="h-[18px] w-[18px] stroke-[1.6]" />
            <span
              v-if="cartStore.totalQuantity > 0"
              class="numeric absolute -right-1 -top-0.5 flex h-4 min-w-[16px] items-center justify-center rounded-full bg-accent px-1 text-[10px] font-medium text-surface-card"
            >
              {{ cartStore.totalQuantity }}
            </span>
          </button>
        </div>
      </div>

      <!-- Expandable Instant Search Overlay -->
      <InstantSearchBar :is-open="searchStore.isSearchOpen" />

      <!-- Mobile Navigation Drawer -->
      <div
        v-if="storefrontStore.uiState.isMobileMenuOpen"
        class="border-t border-line bg-surface-card px-6 py-4 md:hidden"
      >
        <nav class="flex flex-col gap-3.5">
          <RouterLink
            to="/shop"
            class="text-sm text-content-primary"
            @click="storefrontAction.closeMobileMenu"
          >
            {{ t('nav.shop') }}
          </RouterLink>
          <RouterLink
            to="/offers"
            class="text-sm text-content-primary"
            @click="storefrontAction.closeMobileMenu"
          >
            {{ t('nav.offers') }}
          </RouterLink>
          <RouterLink
            :to="memberSessionStore.isAuthenticated ? '/member' : '/login'"
            class="text-sm text-content-primary"
            @click="storefrontAction.closeMobileMenu"
          >
            {{ t('nav.member') }}
          </RouterLink>
          <RouterLink
            v-if="memberSessionStore.isAdmin"
            to="/admin"
            class="text-sm font-medium text-accent"
            @click="storefrontAction.closeMobileMenu"
          >
            {{ t('nav.admin') }}
          </RouterLink>
        </nav>
      </div>
    </header>

    <!-- Page Body -->
    <main class="flex-1">
      <RouterView />
    </main>

    <!-- Minimal Hairline Footer -->
    <footer class="border-t border-line bg-surface-card">
      <div
        class="mx-auto flex max-w-[1440px] flex-col items-start justify-between gap-6 px-6 py-14 sm:flex-row sm:items-center lg:px-10 lg:py-16"
      >
        <div>
          <p class="text-sm font-medium tracking-[0.26em] text-content-primary">
            {{ t('brand.name') }}
          </p>
          <p class="mt-1.5 text-xs text-content-muted">{{ t('brand.tagline') }}</p>
        </div>
        <div class="flex flex-wrap items-center gap-6 text-xs text-content-secondary">
          <RouterLink to="/shop" class="hover:text-content-primary">{{ t('nav.shop') }}</RouterLink>
          <RouterLink to="/offers" class="hover:text-content-primary">
            {{ t('nav.offers') }}
          </RouterLink>
          <RouterLink to="/member" class="hover:text-content-primary">
            {{ t('nav.member') }}
          </RouterLink>
          <span class="text-content-muted">© 2026 {{ t('brand.copyright') }}</span>
        </div>
      </div>
    </footer>

    <CartDrawer />

    <UiModal
      v-if="isPreviewMode"
      :is-open="isPreviewNoticeOpen"
      :title="t('common.previewNoticeTitle')"
      max-width-class="max-w-md"
      @close="dismissPreviewNotice"
    >
      <p class="text-sm leading-relaxed text-content-secondary">
        {{ t('common.previewDisclaimer') }}
      </p>
      <template #footer>
        <UiButton variant="primary" size="md" @click="dismissPreviewNotice">
          {{ t('common.previewNoticeConfirm') }}
        </UiButton>
      </template>
    </UiModal>
  </div>
</template>
