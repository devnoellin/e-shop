import type { Config } from 'tailwindcss'

export default {
  content: ['./index.html', './src/**/*.{vue,ts,tsx}'],
  theme: {
    extend: {
      colors: {
        // 方案 B：畫廊雜誌・非對稱策展（日式無印低飽和色票）
        surface: {
          base: '#FAFAFA',
          card: '#FFFFFF',
          elevated: '#F2EFE9',
          hover: '#EAE5DC',
        },
        line: {
          DEFAULT: '#E5E2DC',
          bright: '#CFCAC0',
        },
        brand: {
          DEFAULT: '#262422',
          hover: '#3B3835',
          deep: '#191715',
          light: '#5F5B56',
          soft: 'rgba(38, 36, 34, 0.06)',
        },
        accent: {
          DEFAULT: '#8F3A32',
          hover: '#742E27',
          light: '#B05D54',
          soft: 'rgba(143, 58, 50, 0.10)',
        },
        wood: {
          DEFAULT: '#8C735B',
          light: '#C6B5A1',
          soft: 'rgba(140, 115, 91, 0.12)',
        },
        status: {
          success: '#3F7255',
          'success-soft': 'rgba(63, 114, 85, 0.12)',
          warning: '#A67C37',
          'warning-soft': 'rgba(166, 124, 55, 0.14)',
          danger: '#A8423F',
          'danger-soft': 'rgba(168, 66, 63, 0.12)',
        },
        content: {
          primary: '#262422',
          secondary: '#5F5B56',
          muted: '#8E8982',
        },
      },
      fontFamily: {
        serif: ['"Cormorant Garamond"', '"Noto Serif TC"', 'Georgia', 'serif'],
        sans: ['Inter', '"Noto Sans TC"', 'system-ui', 'sans-serif'],
        mono: ['"JetBrains Mono"', 'ui-monospace', 'SFMono-Regular', 'monospace'],
      },
      boxShadow: {
        gallery: '0 8px 30px rgba(38, 36, 34, 0.06)',
        drawer: '-12px 0 36px rgba(38, 36, 34, 0.10)',
      },
    },
  },
  plugins: [],
} satisfies Config
