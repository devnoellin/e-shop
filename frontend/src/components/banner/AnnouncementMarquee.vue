<script setup lang="ts">
import { computed } from 'vue'
import { useLocalizedField } from '@/core/i18n/localize'
import type { MarqueeDto } from '@/core/types/commerceTypes'

interface AnnouncementMarqueeProps {
  items: MarqueeDto[]
}

const props = defineProps<AnnouncementMarqueeProps>()

const emit = defineEmits<{
  select: [linkUrl: string]
}>()

const REPEAT_COPIES = ['copy-1', 'copy-2', 'copy-3', 'copy-4'] as const
const { tField } = useLocalizedField()

const displayItems = computed(() => {
  if (props.items.length === 0) {
    return []
  }

  return REPEAT_COPIES.flatMap((copyKey) =>
    props.items.map((item) => ({
      entryKey: `${copyKey}-${item.id}`,
      item,
    })),
  )
})
</script>

<template>
  <div
    v-if="displayItems.length > 0"
    class="marquee-wrapper overflow-hidden bg-brand text-[#F5F3EE]"
  >
    <div class="marquee-track py-2">
      <button
        v-for="entry in displayItems"
        :key="entry.entryKey"
        type="button"
        class="mx-8 inline-flex shrink-0 items-center gap-6 whitespace-nowrap text-[11px] tracking-[0.14em] transition-opacity hover:opacity-75 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-[#F5F3EE]/60"
        @click="emit('select', entry.item.linkUrl || '/offers')"
      >
        <span>{{ tField(entry.item.textZh, entry.item.textEn) }}</span>
        <span class="text-[#8E8982]">·</span>
      </button>
    </div>
  </div>
</template>
