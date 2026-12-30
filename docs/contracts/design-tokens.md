# e-shop｜視覺樣式規範

本系統採用低飽和畫廊雜誌風格、1px 細格線與高留白排版，以中性建築色調與明確比例突顯商品攝影與資訊層級。

## 1. 色彩規範（對齊 Tailwind 設定）

- **背景層次**
  - `surface.base`: `#FAFAFA`（建築畫廊白）
  - `surface.card`: `#FFFFFF`（純白卡片）
  - `surface.elevated`: `#F2EFE9`（柔麻石色，商品攝影底色與優惠區塊）
  - `surface.hover`: `#EAE5DC`（微暖懸停）
- **1px 細格線**
  - `line.DEFAULT`: `#E5E2DC`
  - `line.bright`: `#CFCAC0`
- **品牌與點綴**
  - `brand.DEFAULT`: `#262422`（溫潤墨炭，用於頂部跑馬燈與主按鈕）
  - `brand.hover`: `#3B3835`
  - `brand.soft`: `rgba(38, 36, 34, 0.06)`
  - `accent.DEFAULT`: `#8F3A32`（克制赤陶紅，用於輪播進度條、優惠微標、購物車數量點）
  - `accent.soft`: `rgba(143, 58, 50, 0.10)`
  - `wood.DEFAULT`: `#8C735B`（低飽和暖木色，用於次要裝飾與材質分區）
- **文字層次**
  - `content.primary`: `#262422`
  - `content.secondary`: `#5F5B56`
  - `content.muted`: `#8E8982`
- **低飽和語意色**
  - `status.success`: `#3F7255`（抹茶霧綠）
  - `status.warning`: `#A67C37`（麥穗赭黃）
  - `status.danger`: `#A8423F`（沉穩磚紅）

## 2. 字體與排版規範

- **大標襯線（Display Serif）**：`'Cormorant Garamond', 'Noto Serif TC', Georgia, serif`
- **內文無襯線（Sans）**：`'Inter', 'Noto Sans TC', system-ui, sans-serif`
- **數據等寬（Mono）**：`'JetBrains Mono', ui-monospace, monospace`（所有價格、庫存數、折抵金額、訂單號一律套用 `font-mono tabular-nums`）
- **圓角與邊界**：採極簡銳利轉角（`rounded-none` 或 `rounded-[2px]`），以 `1px solid #E5E2DC` 細格線取代厚重陰影。
