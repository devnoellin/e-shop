import { fileURLToPath, URL } from 'node:url'
import { defineConfig, loadEnv, type Plugin } from 'vite'
import vue from '@vitejs/plugin-vue'

function createPreviewNoIndexPlugin(): Plugin {
  return {
    name: 'preview-noindex',
    transformIndexHtml(html) {
      return html.replace(
        '</head>',
        '    <meta name="robots" content="noindex, nofollow" />\n  </head>',
      )
    },
    generateBundle() {
      this.emitFile({
        type: 'asset',
        fileName: 'robots.txt',
        source: 'User-agent: *\nDisallow: /\n',
      })
    },
  }
}

export default defineConfig(({ command, mode }) => {
  const env = loadEnv(mode, process.cwd(), '')
  const isBuildCommand = command === 'build'
  const isPreviewMode = mode === 'preview'
  const isMockRequested = env.VITE_USE_MOCK === 'true' || process.env.VITE_USE_MOCK === 'true'

  // 雙重防線 1：正式打包建置（非 preview 模式）時嚴禁啟用 Mock Data，直接中斷建置避免誤上線
  if (isBuildCommand && !isPreviewMode && isMockRequested) {
    throw new Error(
      '[Build Guard] 正式打包環境嚴禁啟用 VITE_USE_MOCK=true，請移除 Mock 環境變數後再重新建置！',
    )
  }

  // 雙重防線 2：一般正式 build 模式強制鎖死為 false，讓 Rollup 100% Tree-Shake 移除 src/mocks/
  const isMockEnabled = (!isBuildCommand && isMockRequested) || isPreviewMode

  return {
    plugins: isPreviewMode ? [vue(), createPreviewNoIndexPlugin()] : [vue()],
    resolve: {
      alias: {
        '@': fileURLToPath(new URL('./src', import.meta.url)),
      },
    },
    define: {
      __APP_ENABLE_MOCK__: JSON.stringify(isMockEnabled),
      __APP_PREVIEW_MODE__: JSON.stringify(isPreviewMode),
    },
    build: {
      rolldownOptions: {
        output: {
          minify: {
            compress: {
              dropConsole: true,
              dropDebugger: true,
            },
          },
          manualChunks(id) {
            if (id.includes('node_modules/axios')) {
              return 'http-vendor'
            }
            if (
              id.includes('node_modules/vue') ||
              id.includes('node_modules/pinia') ||
              id.includes('node_modules/vue-router') ||
              id.includes('node_modules/vue-i18n')
            ) {
              return 'vue-vendor'
            }

            return undefined
          },
        },
      },
    },
    server: {
      port: 5173,
      proxy: {
        '/api': {
          target: env.VITE_BACKEND_PROXY_TARGET || 'http://localhost:5080',
          changeOrigin: true,
        },
        '/hubs': {
          target: env.VITE_BACKEND_PROXY_TARGET || 'http://localhost:5080',
          changeOrigin: true,
          ws: true,
        },
      },
    },
  }
})
