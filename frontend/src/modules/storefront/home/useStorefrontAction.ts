import { storefrontApi } from '@/api'
import { ApiClientError } from '@/core/http/httpTypes'
import { i18n } from '@/core/i18n'
import { router } from '@/core/router'
import { useToast } from '@/core/toast/toastService'
import { useStorefrontStore } from './useStorefrontStore'

const CAROUSEL_AUTOPLAY_INTERVAL_MS = 6500
const CAROUSEL_SWIPE_THRESHOLD_PX = 42

let heroAutoplayTimer: number | null = null
let heroKeydownListener: ((event: KeyboardEvent) => void) | null = null

type StorefrontStoreInstance = ReturnType<typeof useStorefrontStore>

function createHeroNavigationActions(storefrontStore: StorefrontStoreInstance) {
  function goNextSlide(): void {
    const totalSlides = storefrontStore.totalSlides

    if (totalSlides <= 1) {
      return
    }
    storefrontStore.uiState.heroSlideIndex = (storefrontStore.currentIndex + 1) % totalSlides
  }

  function goPrevSlide(): void {
    const totalSlides = storefrontStore.totalSlides

    if (totalSlides <= 1) {
      return
    }
    storefrontStore.uiState.heroSlideIndex =
      (storefrontStore.currentIndex - 1 + totalSlides) % totalSlides
  }

  function selectHeroSlide(index: number): void {
    storefrontStore.uiState.heroSlideIndex = index
  }

  function stopHeroAutoplay(): void {
    if (heroAutoplayTimer !== null) {
      window.clearInterval(heroAutoplayTimer)
      heroAutoplayTimer = null
    }
  }

  function startHeroAutoplay(): void {
    stopHeroAutoplay()
    heroAutoplayTimer = window.setInterval(() => {
      goNextSlide()
    }, CAROUSEL_AUTOPLAY_INTERVAL_MS)
  }

  async function navigateToActiveBanner(): Promise<void> {
    const ctaLink = storefrontStore.activeBanner?.ctaLink || '/shop'

    await router.push(ctaLink)
  }

  return {
    goNextSlide,
    goPrevSlide,
    selectHeroSlide,
    startHeroAutoplay,
    stopHeroAutoplay,
    navigateToActiveBanner,
  }
}

function createHeroInteractionActions(
  storefrontStore: StorefrontStoreInstance,
  navigation: ReturnType<typeof createHeroNavigationActions>,
) {
  function handleHeroTouchStart(event: TouchEvent): void {
    storefrontStore.uiState.heroTouchStartX = event.changedTouches[0]?.clientX ?? 0
  }

  function handleHeroTouchEnd(event: TouchEvent): void {
    const clientX = event.changedTouches[0]?.clientX ?? 0
    const delta = clientX - storefrontStore.uiState.heroTouchStartX

    if (Math.abs(delta) < CAROUSEL_SWIPE_THRESHOLD_PX) {
      return
    }
    if (delta < 0) {
      navigation.goNextSlide()
    } else {
      navigation.goPrevSlide()
    }
  }

  function handleHeroKeydown(event: KeyboardEvent): void {
    if (event.key === 'ArrowRight') {
      navigation.goNextSlide()
    }
    if (event.key === 'ArrowLeft') {
      navigation.goPrevSlide()
    }
  }

  function mountHeroCarousel(): void {
    navigation.startHeroAutoplay()
    if (heroKeydownListener !== null) {
      window.removeEventListener('keydown', heroKeydownListener)
    }
    heroKeydownListener = handleHeroKeydown
    window.addEventListener('keydown', heroKeydownListener)
  }

  function unmountHeroCarousel(): void {
    navigation.stopHeroAutoplay()
    if (heroKeydownListener !== null) {
      window.removeEventListener('keydown', heroKeydownListener)
      heroKeydownListener = null
    }
  }

  return {
    handleHeroTouchStart,
    handleHeroTouchEnd,
    mountHeroCarousel,
    unmountHeroCarousel,
  }
}

function createStorefrontUiActions(storefrontStore: StorefrontStoreInstance) {
  function selectCategorySlug(slug: string): void {
    storefrontStore.activeCategorySlug = slug
  }

  function toggleMobileMenu(): void {
    storefrontStore.uiState.isMobileMenuOpen = !storefrontStore.uiState.isMobileMenuOpen
  }

  function closeMobileMenu(): void {
    storefrontStore.uiState.isMobileMenuOpen = false
  }

  async function openProduct(slug: string): Promise<void> {
    await router.push(`/products/${slug}`)
  }

  return {
    selectCategorySlug,
    toggleMobileMenu,
    closeMobileMenu,
    openProduct,
  }
}

export function useStorefrontAction() {
  const storefrontStore = useStorefrontStore()
  const toast = useToast()
  const heroNavigation = createHeroNavigationActions(storefrontStore)
  const heroInteractions = createHeroInteractionActions(storefrontStore, heroNavigation)
  const uiActions = createStorefrontUiActions(storefrontStore)

  async function loadHome(forceRefresh = false): Promise<void> {
    if (storefrontStore.isLoaded && !forceRefresh) {
      return
    }
    storefrontStore.isLoading = true

    try {
      const payload = await storefrontApi.getHome()

      storefrontStore.marquees = payload.marquees
      storefrontStore.banners = payload.banners
      storefrontStore.categories = payload.categories
      storefrontStore.featuredProducts = payload.featuredProducts
      storefrontStore.highlightCoupons = payload.highlightCoupons
      storefrontStore.isLoaded = true
    } catch (error) {
      const message =
        error instanceof ApiClientError ? error.message : i18n.global.t('home.loadFailedFallback')

      toast.error(message)
    } finally {
      storefrontStore.isLoading = false
    }
  }

  return {
    loadHome,
    ...heroNavigation,
    ...heroInteractions,
    ...uiActions,
  }
}
