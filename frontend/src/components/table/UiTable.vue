<script setup lang="ts" generic="T extends object">
export interface UiTableColumn {
  key: string
  label: string
  align?: 'left' | 'center' | 'right'
  widthClass?: string
}

interface UiTableProps {
  columns: UiTableColumn[]
  rows: T[]
  rowKey: keyof T & string
  emptyText?: string
  loadingText?: string
  isLoading?: boolean
}

withDefaults(defineProps<UiTableProps>(), {
  emptyText: '',
  loadingText: 'Loading...',
  isLoading: false,
})

function resolveAlignClass(align?: 'left' | 'center' | 'right'): string {
  if (align === 'right') {
    return 'text-right'
  }
  if (align === 'center') {
    return 'text-center'
  }

  return 'text-left'
}

function resolveRowKey(row: T, key: keyof T & string): string {
  return String(row[key])
}

function resolveCellValue(row: T, key: string): unknown {
  return Reflect.get(row, key)
}
</script>

<template>
  <div class="w-full overflow-x-auto border border-line bg-surface-card">
    <table class="w-full border-collapse text-sm">
      <thead>
        <tr class="border-b border-line bg-surface-elevated">
          <th
            v-for="column in columns"
            :key="column.key"
            class="whitespace-nowrap px-4 py-3 text-[11px] font-medium uppercase tracking-[0.12em] text-content-secondary"
            :class="[resolveAlignClass(column.align), column.widthClass ?? '']"
          >
            {{ column.label }}
          </th>
        </tr>
      </thead>
      <tbody v-if="isLoading">
        <tr>
          <td :colspan="columns.length" class="px-4 py-10 text-center text-xs text-content-muted">
            {{ loadingText }}
          </td>
        </tr>
      </tbody>
      <tbody v-else-if="rows.length === 0">
        <tr>
          <td :colspan="columns.length" class="px-4 py-12 text-center text-sm text-content-muted">
            {{ emptyText }}
          </td>
        </tr>
      </tbody>
      <tbody v-else class="divide-y divide-line">
        <tr
          v-for="row in rows"
          :key="resolveRowKey(row, rowKey)"
          class="transition-colors hover:bg-surface-base"
        >
          <td
            v-for="column in columns"
            :key="column.key"
            class="whitespace-nowrap px-4 py-3.5 text-content-primary"
            :class="resolveAlignClass(column.align)"
          >
            <slot :name="`cell-${column.key}`" :row="row" :value="resolveCellValue(row, column.key)">
              {{ resolveCellValue(row, column.key) }}
            </slot>
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>
