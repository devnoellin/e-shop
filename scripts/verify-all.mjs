#!/usr/bin/env node
import { execSync } from 'node:child_process'
import fs from 'node:fs'
import path from 'node:path'
import { fileURLToPath } from 'node:url'

const rootDir = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..')
const args = new Set(process.argv.slice(2))
const isFrontendOnly = args.has('--frontend-only')
const isBackendOnly = args.has('--backend-only')

function runStep(title, command) {
  console.log(`\n▶ ${title}`)
  execSync(command, { cwd: rootDir, stdio: 'inherit' })
}

runStep('驗證 i18n 雙語對齊與 @ 跳脫安全', 'node scripts/verify-i18n-sync.mjs')
runStep('執行全站紅線靜態掃描', 'node scripts/verify-guardrails.mjs')

if (!isBackendOnly) {
  runStep('前端 TypeScript 型別檢查', 'npm --prefix frontend run type-check')
  runStep('前端 ESLint', 'npm --prefix frontend run lint')
  runStep('前端 Vitest 單元測試', 'npm --prefix frontend run test:unit')
  runStep('前端 Production 建置', 'npm --prefix frontend run build')

  const distDir = path.join(rootDir, 'frontend/dist')
  for (const entry of fs.readdirSync(path.join(distDir, 'assets'))) {
    if (!entry.endsWith('.js')) continue
    const text = fs.readFileSync(path.join(distDir, 'assets', entry), 'utf8')
    if (text.includes('eshopMockStore') || text.includes('mockHttpAdapter')) {
      throw new Error(`Production dist 偵測到 Mock 殘留：${entry}`)
    }
  }
  console.log('✅ Production dist 零 Mock 殘留確認通過。')
}

if (!isFrontendOnly) {
  runStep('後端 .NET 10 建置', 'dotnet build backend/EShop.sln')
  runStep('後端 xUnit 測試', 'dotnet test backend/EShop.sln --no-build')
}

console.log('\n🎉 全專案 DoD 驗收全數通過！')
