<script setup lang="ts">
import { computed } from 'vue'
import {
  detectCardBrand,
  formatCardDigitGroups,
  formatMaskedCvv,
  resolveCardSurfaceStyle,
} from '../cardFormatters'

interface CreditCardPreviewProps {
  cardNumber: string
  cardHolder: string
  cardExpiry: string
  cardCvv: string
  isFlipped: boolean
}

const props = defineProps<CreditCardPreviewProps>()

const DIGIT_GROUP_SLOTS = ['slot-1', 'slot-2', 'slot-3', 'slot-4'] as const

const cardBrand = computed(() => detectCardBrand(props.cardNumber))
const digitGroups = computed(() =>
  formatCardDigitGroups(props.cardNumber).map((digits, slotIdx) => ({
    slot: DIGIT_GROUP_SLOTS[slotIdx] ?? `slot-${slotIdx}`,
    digits,
  })),
)
const cardSurfaceStyle = computed(() => resolveCardSurfaceStyle(cardBrand.value))
const maskedCvv = computed(() => formatMaskedCvv(props.cardCvv))
</script>

<template>
  <div class="mx-auto w-full max-w-[390px] [perspective:1100px]">
    <div
      class="relative aspect-[1.586/1] w-full transition-transform duration-700 [transform-style:preserve-3d]"
      :class="isFlipped ? '[transform:rotateY(180deg)]' : ''"
    >
      <!-- 卡片正面 -->
      <div
        class="absolute inset-0 flex flex-col justify-between overflow-hidden rounded-[14px] p-6 text-[#F5F2EC] shadow-[0_20px_42px_-16px_rgba(24,22,20,0.48)] ring-1 ring-inset ring-white/15 [backface-visibility:hidden]"
        :style="cardSurfaceStyle"
      >
        <!-- 低飽和金屬刷紋與微光澤 -->
        <div
          class="pointer-events-none absolute inset-0 opacity-90"
          style="
            background:
              radial-gradient(circle at 16% 12%, rgba(226, 211, 189, 0.22), transparent 52%),
              radial-gradient(circle at 88% 90%, rgba(198, 181, 161, 0.12), transparent 48%),
              repeating-linear-gradient(
                118deg,
                rgba(255, 255, 255, 0.018) 0px,
                rgba(255, 255, 255, 0.018) 1px,
                transparent 1px,
                transparent 3px
              );
          "
        />

        <!-- 幾何細線裝飾 -->
        <svg
          class="pointer-events-none absolute -right-10 -top-10 h-48 w-48 opacity-[0.07]"
          viewBox="0 0 200 200"
          fill="none"
        >
          <circle cx="100" cy="100" r="88" stroke="#E8DCC8" stroke-width="0.8" />
          <circle cx="100" cy="100" r="64" stroke="#E8DCC8" stroke-width="0.6" />
        </svg>

        <!-- 上方列：品牌字標與發卡組織標誌 -->
        <div class="relative z-10 flex items-center justify-between">
          <div class="flex items-center gap-2.5">
            <span class="h-1.5 w-1.5 rounded-full bg-[#D5C3A8]" />
            <span class="text-[11px] font-medium tracking-[0.26em] text-[#E6DDD0]">
              E-SHOP
            </span>
            <span class="text-[9px] uppercase tracking-[0.18em] text-[#9E9589]">
              TITANIUM
            </span>
          </div>

          <!-- 發卡組織標誌 -->
          <div class="flex h-6 items-center">
            <span
              v-if="cardBrand === 'VISA'"
              class="font-serif text-lg font-semibold italic tracking-[0.14em] text-[#F5F2EC]"
            >
              VISA
            </span>
            <div v-else-if="cardBrand === 'MASTERCARD'" class="flex items-center">
              <span class="h-5 w-5 rounded-full bg-[#B25447]/90" />
              <span class="-ml-2 h-5 w-5 rounded-full bg-[#D1A266]/85" />
            </div>
            <div v-else-if="cardBrand === 'JCB'" class="flex items-center gap-0.5">
              <span class="flex h-4 w-3.5 items-center justify-center rounded-[2px] bg-[#4A6B82] text-[8px] font-semibold text-white">J</span>
              <span class="flex h-4 w-3.5 items-center justify-center rounded-[2px] bg-[#A6534A] text-[8px] font-semibold text-white">C</span>
              <span class="flex h-4 w-3.5 items-center justify-center rounded-[2px] bg-[#527A63] text-[8px] font-semibold text-white">B</span>
            </div>
            <span v-else class="text-[10px] uppercase tracking-[0.22em] text-[#ABA296]">
              PAY
            </span>
          </div>
        </div>

        <!-- 中間列：香檳金晶片與感應圖示 -->
        <div class="relative z-10 flex items-center gap-3.5">
          <svg class="h-8 w-11 shrink-0 drop-shadow-[0_1px_2px_rgba(0,0,0,0.45)]" viewBox="0 0 48 34" fill="none">
            <defs>
              <linearGradient id="emvGold" x1="0" y1="0" x2="48" y2="34" gradientUnits="userSpaceOnUse">
                <stop offset="0%" stop-color="#E8DBC5" />
                <stop offset="48%" stop-color="#C8B494" />
                <stop offset="100%" stop-color="#9E8A6E" />
              </linearGradient>
            </defs>
            <rect x="0.5" y="0.5" width="47" height="33" rx="6" fill="url(#emvGold)" stroke="#F3E9D8" stroke-opacity="0.45" />
            <path d="M16 1V33M32 1V33M1 12H16M32 12H47M1 22H16M32 22H47" stroke="#5B4D3B" stroke-opacity="0.42" stroke-width="0.9" />
            <rect x="16" y="10" width="16" height="14" rx="2" stroke="#5B4D3B" stroke-opacity="0.42" stroke-width="0.9" />
          </svg>

          <svg class="h-4 w-4 text-[#C6B8A4]/75" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.6" stroke-linecap="round">
            <path d="M8.5 16.5a6.5 6.5 0 0 0 0-9" />
            <path d="M12 19a10 10 0 0 0 0-14" />
            <path d="M15.5 21a13.5 13.5 0 0 0 0-18" />
          </svg>
        </div>

        <!-- 卡號四組等距排版 -->
        <div class="relative z-10 grid grid-cols-4 gap-2 pt-1">
          <span
            v-for="group in digitGroups"
            :key="group.slot"
            class="numeric text-[17px] font-normal tracking-[0.14em] text-[#FAF8F4] drop-shadow-[0_1px_1px_rgba(0,0,0,0.55)]"
          >
            {{ group.digits }}
          </span>
        </div>

        <!-- 下方列：持卡人與有效期限 -->
        <div class="relative z-10 flex items-end justify-between border-t border-white/10 pt-3">
          <div class="min-w-0 pr-4">
            <p class="text-[8px] uppercase tracking-[0.2em] text-[#9E968B]">CARDHOLDER</p>
            <p class="mt-0.5 truncate text-xs font-medium tracking-[0.12em] text-[#F2ECE2]">
              {{ cardHolder || 'YOUR NAME' }}
            </p>
          </div>
          <div class="shrink-0 text-right">
            <p class="text-[8px] uppercase tracking-[0.2em] text-[#9E968B]">VALID THRU</p>
            <p class="numeric mt-0.5 text-xs font-medium tracking-[0.12em] text-[#F2ECE2]">
              {{ cardExpiry || 'MM/YY' }}
            </p>
          </div>
        </div>
      </div>

      <!-- 卡片背面（聚焦安全碼欄位時翻轉顯示） -->
      <div
        class="absolute inset-0 flex flex-col justify-between overflow-hidden rounded-[14px] py-5 text-[#F5F2EC] shadow-[0_20px_42px_-16px_rgba(24,22,20,0.48)] ring-1 ring-inset ring-white/15 [backface-visibility:hidden] [transform:rotateY(180deg)]"
        :style="cardSurfaceStyle"
      >
        <!-- 磁條 -->
        <div class="mt-1 h-10 w-full bg-[#100F0E]" />

        <!-- 簽名欄與安全碼框 -->
        <div class="px-6">
          <p class="mb-1 text-right text-[8px] uppercase tracking-[0.2em] text-[#9E968B]">
            SECURITY CODE
          </p>
          <div class="flex h-9 items-center justify-between overflow-hidden rounded-[3px] bg-[#EDE8DF]">
            <div
              class="h-full flex-1 opacity-55"
              style="
                background: repeating-linear-gradient(
                  -45deg,
                  #ded7ca 0px,
                  #ded7ca 2px,
                  #f3efe7 2px,
                  #f3efe7 5px
                );
              "
            />
            <span class="numeric bg-[#FAF8F4] px-3.5 py-2 text-xs font-semibold tracking-[0.2em] text-[#262422]">
              {{ maskedCvv }}
            </span>
          </div>
        </div>

        <!-- 背面加密標示 -->
        <div class="flex items-center justify-between px-6 text-[9px] tracking-[0.14em] text-[#8F877C]">
          <span>E-SHOP JAPAN · 3D SECURE</span>
          <span class="numeric">TLS 256-BIT</span>
        </div>
      </div>
    </div>
  </div>
</template>
