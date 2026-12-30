# e-shop｜產品規格書

## 1. 產品定位與視覺風格

- **專案名稱**：`e-shop`
- **視覺方向**：低飽和畫廊雜誌風格、1px 細格線與高留白排版——以建築純白（`#FAFAFA`）、1px 細格線（`#E5E2DC`）、柔麻石色（`#F2EFE9`）、溫潤墨炭（`#262422`）與克制赤陶紅點綴（`#8F3A32`）打造高秩序感、低視覺干擾的線上商店（詳見[視覺樣式規範](./contracts/design-tokens.md)）。
- **語系**：完整支援 `zh-TW`（台灣繁體中文，預設）與 `en-US`（English）。

## 2. 核心功能範圍

1. **首頁策展（Storefront）**：
   - 頂部深墨炭跑馬燈公告列（支援多則輪播、移入暫停、後台可維護）
   - 左文右圖 40/60 非對稱主視覺輪播廣告（3 檔實景主視覺、`01 — 03` 進度條、左右與點擊切換、自動輪播）
   - 三欄 1px 格線 Bento 策展區（亞麻織品、香氛日常、會員優惠中心導覽）
   - 精選生活選物商品畫廊（分類頁籤即時篩選、快速加購物車、收藏愛心）
2. **商品探索與詳情（Catalog）**：
   - 分類篩選、關鍵字搜尋、價格／最新排序
   - 商品詳情頁：規格／顏色 SKU 選擇、即時庫存標示、數量加減、加入購物車、收藏切換
3. **購物車與結帳（Cart & Checkout）**：
   - 全站右側滑出購物車抽屜（Cart Drawer）與完整購物車頁面
   - 訪客本地購物車，登入後自動合併至會員購物車
   - 結帳流程：收件地址選擇／填寫、點選已領取優惠券或輸入折扣碼即時試算、滿額免運、含 `Idempotency-Key` 冪等下單
4. **優惠與領券引擎（Promotions）**：
   - 領券中心頁：展示全站開放優惠券並支援一鍵領取至會員錢包
   - 支援滿額現折（`FixedAmount`）、百分比折扣含上限（`Percentage`）、免運券（`FreeShipping`）
   - 完整核銷檢核：最低消費門檻、生效期間、全站發放總量與每人限領次數
5. **身分驗證（Auth）**：
   - 記憶體短效 JWT Access Token + `HttpOnly` Refresh Cookie 輪換機制
   - 新會員註冊自動獲贈新客首購優惠券
   - 角色分流：`Member`（會員中心）與 `Admin`（管理後台）
6. **會員中心與後台管理（Member Center & Admin Backoffice）**：
   - 會員中心：個人檔案、密碼變更、收件地址簿、我的訂單與狀態追蹤、我的優惠券錢包、商品收藏清單
   - 後台管理（`Admin`）：營運 KPI 總覽、會員管理與角色／狀態控管、商品與庫存管理、優惠券建立與啟停、首頁跑馬燈與輪播廣告排程管理、訂單履約狀態推進

## 3. 功能能力清冊（Capability Map）

系統依業務領域與獨立能力切分前後端模組。前端單一能力置於 `src/modules/<capability>/`，同一領域包含多項獨立能力時採兩層目錄 `src/modules/<domain>/<capability>/`，維持「1 主視圖 : 1 Store : 1 Action」的職責邊界，單一領域子元件隨所屬模組同置。跨模組無狀態 UI 控制項依類型組織於 `src/components/<controlType>/` 並採直接檔案匯入；`src/core/` 僅承載全站基礎設施；前端測試統一置於 `frontend/tests/`。

| 領域（Domain） | 獨立能力（Capability） | 前端模組路徑 | 專屬 Store / Action | 後端 Feature / Controller | API 路徑 |
| --- | --- | --- | --- | --- | --- |
| 首頁策展 | 商店首頁與主視覺輪播 | `src/modules/storefront/home/` | `useStorefrontStore` / `useStorefrontAction` | `Features/Storefront` / `StorefrontController` | `GET /api/v1/storefront/home` |
| 首頁策展 | 全站即時搜尋浮層 | `src/modules/storefront/search/` | `useSearchStore` / `useSearchAction` | —（即時比對首頁精選並導向商品清單） | — |
| 商品目錄 | 商品清單、分類與篩選 | `src/modules/catalog/list/` | `useCatalogListStore` / `useCatalogListAction` | `Features/Catalog` / `ProductsController` | `GET /api/v1/products`, `GET /api/v1/products/categories` |
| 商品目錄 | 商品詳情、規格選擇與畫廊燈箱 | `src/modules/catalog/detail/` | `useCatalogDetailStore` / `useCatalogDetailAction` | `Features/Catalog` / `ProductsController` | `GET /api/v1/products/{slug}` |
| 促銷優惠 | 領券中心、一鍵領取與優惠推薦運算 | `src/modules/promotion/` | `usePromotionStore` / `usePromotionAction` | `Features/Promotions` / `PromotionsController` | `GET /api/v1/promotions/coupons`, `POST /api/v1/promotions/coupons/{code}/claim` |
| 購物車 | 購物車頁面、側邊抽屜與優惠折扣試算 | `src/modules/cart/` | `useCartStore` / `useCartAction` | `Features/Carts` / `CartController` | `GET/POST/PUT/DELETE /api/v1/cart/**`, `POST /api/v1/promotions/preview` |
| 結帳流程 | 結帳收件資訊、電子發票、訂單摘要與送單 | `src/modules/checkout/` | `useCheckoutStore` / `useCheckoutAction` | `Features/Orders` / `OrdersController` | `POST /api/v1/orders` |
| 付款領域 | 付款方式選擇與互動面板 | `src/modules/payment/method/` | `usePaymentStore` / `usePaymentAction` | `Features/Orders` / `OrdersController` | `POST /api/v1/orders`（搭配付款方式欄位） |
| 付款領域 | 付款確認與 3D Secure 授權彈窗 | `src/modules/payment/confirm/` | `usePaymentConfirmStore` / `usePaymentConfirmAction` | —（付款授權確認與 Escape 關閉） | — |
| 帳戶認證 | 會員登入 | `src/modules/login/` | `useLoginStore` / `useLoginAction` | `Features/Auth` / `AuthController` | `POST /api/v1/auth/login`, `POST /api/v1/auth/logout` |
| 帳戶認證 | 會員註冊 | `src/modules/register/` | `useRegisterStore` / `useRegisterAction` | `Features/Auth` / `AuthController` | `POST /api/v1/auth/register` |
| 會員領域 | 工作階段、靜默續約與登出 | `src/modules/member/session/` | `useMemberSessionStore` / `useMemberSessionAction` | `Features/Auth` / `AuthController` | `GET /api/v1/auth/session-status`, `POST /api/v1/auth/refresh`, `POST /api/v1/auth/logout` |
| 會員領域 | 會員中心頁籤外殼 | `src/modules/member/center/` | `useMemberCenterStore` / `useMemberCenterAction` | —（協調子能力） | — |
| 會員領域 | 個人檔案與密碼變更 | `src/modules/member/profile/` | `useMemberProfileStore` / `useMemberProfileAction` | `Features/Members` / `MembersController` | `GET /api/v1/auth/me`, `PUT /api/v1/members/profile`, `POST /api/v1/members/password` |
| 會員領域 | 會員優惠券錢包 | `src/modules/member/coupons/` | `useMemberCouponsStore` / `useMemberCouponsAction` | `Features/Members` / `MembersController` | `GET /api/v1/members/coupons` |
| 會員領域 | 收件地址簿 | `src/modules/member/addresses/` | `useMemberAddressesStore` / `useMemberAddressesAction` | `Features/Members` / `MembersController` | `GET/POST/DELETE /api/v1/members/addresses` |
| 會員領域 | 商品收藏清單 | `src/modules/member/wishlist/` | `useMemberWishlistStore` / `useMemberWishlistAction` | `Features/Members` / `MembersController` | `GET /api/v1/members/wishlist`, `POST /api/v1/members/wishlist/{productId}/toggle` |
| 訂單領域 | 我的訂單清單與取消訂單 | `src/modules/order/list/` | `useOrderListStore` / `useOrderListAction` | `Features/Orders` / `OrdersController` | `GET /api/v1/orders`, `POST /api/v1/orders/{orderNumber}/cancel` |
| 訂單領域 | 訂單明細抽屜與退貨售後申請 | `src/modules/order/detail/` | `useOrderDetailStore` / `useOrderDetailAction` | `Features/Orders` / `OrdersController` | `GET /api/v1/orders/{orderNumber}`, `POST /api/v1/orders/{orderNumber}/return` |
| 後台營運 | 營運 KPI 儀表板總覽 | `src/modules/admin/overview/` | `useAdminOverviewStore` / `useAdminOverviewAction` | `Features/AdminOverview` / `AdminOverviewController` | `GET /api/v1/admin/overview` |
| 後台營運 | 會員清單與角色狀態管理 | `src/modules/admin/members/` | `useAdminMembersStore` / `useAdminMembersAction` | `Features/AdminMembers` / `AdminMembersController` | `GET /api/v1/admin/members`, `PUT /api/v1/admin/members/{id}` |
| 後台營運 | 商品目錄與規格庫存管理 | `src/modules/admin/products/` | `useAdminProductsStore` / `useAdminProductsAction` | `Features/AdminProducts` / `AdminProductsController` | `GET/POST/PUT /api/v1/admin/products`, `PUT /api/v1/admin/variants/{variantId}/stock` |
| 後台營運 | 優惠券活動建立與啟停 | `src/modules/admin/promotions/` | `useAdminPromotionsStore` / `useAdminPromotionsAction` | `Features/AdminPromotions` / `AdminPromotionsController` | `GET/POST/PUT /api/v1/admin/coupons` |
| 後台營運 | 首頁跑馬燈與輪播廣告排程 | `src/modules/admin/content/` | `useAdminContentStore` / `useAdminContentAction` | `Features/AdminContent` / `AdminContentController` | `GET /api/v1/admin/content`, `POST/PUT/DELETE /api/v1/admin/marquees`, `POST/PUT/DELETE /api/v1/admin/banners` |
| 後台營運 | 訂單履約推進與退貨審核 | `src/modules/admin/orders/` | `useAdminOrdersStore` / `useAdminOrdersAction` | `Features/AdminOrders` / `AdminOrdersController` | `GET /api/v1/admin/orders`, `PUT /api/v1/admin/orders/{orderNumber}/status`, `POST /api/v1/admin/orders/{orderNumber}/return/approve\|reject` |
| 系統健康 | 服務存活與資料庫探針 | —（基礎設施端點） | — | `HealthController` | `GET /api/v1/health` |

## 4. 技術棧與品質驗證

- **前端**：Vue 3.5 + TypeScript 5.8 + Pinia + Vue Router + Vue I18n + Axios + Tailwind CSS + Vite 8 + Vitest
- **後端**：.NET 10 Clean Vertical DDD（`EShop.Domain` / `EShop.Application` / `EShop.Infrastructure` / `EShop.Api`）+ EF Core 10 + PostgreSQL 16 + Scalar OpenAPI + xUnit
- **自動化驗證**：根目錄執行 `npm run verify`，涵蓋雙語鍵值同步、靜態架構檢查、單檔行數檢核、ESLint、vue-tsc、Vitest、正式環境零 Mock 建置、`.NET` 0 Warning 編譯與反射架構測試
