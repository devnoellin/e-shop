#!/usr/bin/env node
/**
 * 驗證前端多語系檔（zh-TW.ts 與 en-US.ts）100% Key 對齊，
 * 並檢查是否有未跳脫的裸 `@` 字元（避免 vue-i18n 執行期編譯錯誤）。
 */

import fs from 'node:fs'
import path from 'node:path'
import { fileURLToPath } from 'node:url'

const rootDir = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..')
const zhPath = path.join(rootDir, 'frontend/src/core/i18n/locales/zh-TW.ts')
const enPath = path.join(rootDir, 'frontend/src/core/i18n/locales/en-US.ts')

function loadLocaleObject(filePath) {
  const source = fs.readFileSync(filePath, 'utf8')
  const expression = source.replace(/^\s*export\s+default\s+/m, '').trim().replace(/;?\s*$/, '')
  return new Function(`return (${expression})`)()
}

function flattenEntries(obj, prefix = '', result = new Map()) {
  for (const [key, value] of Object.entries(obj)) {
    const fullKey = prefix ? `${prefix}.${key}` : key
    if (value !== null && typeof value === 'object' && !Array.isArray(value)) {
      flattenEntries(value, fullKey, result)
    } else {
      result.set(fullKey, value)
    }
  }
  return result
}

function findUnescapedAtSymbols(localeName, entries) {
  const violations = []
  for (const [key, value] of entries.entries()) {
    if (typeof value !== 'string') {
      violations.push(`[${localeName}] ${key}: 值必須為字串`)
      continue
    }

    if (value.trim().length === 0) {
      violations.push(`[${localeName}] ${key}: 文案不可為空字串`)
      continue
    }

    // vue-i18n 需將字面 @ 跳脫為 {'@'} 或 {"@"}
    const stripped = value.replace(/\{['"]@['"]\}/g, '')
    if (stripped.includes('@')) {
      violations.push(`[${localeName}] ${key}: 偵測到未跳脫的 '@'，請改寫為 {'@'}（目前值：${value}）`)
    }
  }
  return violations
}

const zhEntries = flattenEntries(loadLocaleObject(zhPath))
const enEntries = flattenEntries(loadLocaleObject(enPath))

const missingInEn = [...zhEntries.keys()].filter((key) => !enEntries.has(key))
const missingInZh = [...enEntries.keys()].filter((key) => !zhEntries.has(key))
const formatViolations = [
  ...findUnescapedAtSymbols('zh-TW', zhEntries),
  ...findUnescapedAtSymbols('en-US', enEntries),
]

const hasErrors = missingInEn.length > 0 || missingInZh.length > 0 || formatViolations.length > 0

if (hasErrors) {
  console.error('\n❌ i18n 雙語對齊與語法驗證失敗！')
  if (missingInEn.length > 0) {
    console.error(`   en-US.ts 缺少 ${missingInEn.length} 個 key：${missingInEn.join(', ')}`)
  }
  if (missingInZh.length > 0) {
    console.error(`   zh-TW.ts 缺少 ${missingInZh.length} 個 key：${missingInZh.join(', ')}`)
  }
  for (const violation of formatViolations) {
    console.error(`   ${violation}`)
  }
  console.error('')
  process.exit(1)
}

console.log(`✅ i18n 驗證通過：zh-TW 與 en-US 共 ${zhEntries.size} 個 key 100% 對齊，無未跳脫 '@'。`)
