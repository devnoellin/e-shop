# E-Shop

以 **Vue 3 + TypeScript + Pinia + Tailwind CSS** 與 **.NET 10 Clean Vertical DDD + PostgreSQL 16 + Docker** 打造的低飽和畫廊雜誌風格全端電商平台。

---

## 畫面預覽

| 前台首頁 | 商品詳情 | 管理後台 |
| :---: | :---: | :---: |
| ![前台首頁](./docs/screenshots/storefront-home.jpg) | ![商品詳情](./docs/screenshots/product-detail.jpg) | ![管理後台](./docs/screenshots/admin-members.jpg) |

---

## 核心功能

- **前台首頁與搜尋**：無縫公告跑馬燈、主視覺輪播、分類篩選策展與全站即時搜尋列。
- **商品目錄與規格選擇**：支援分類、關鍵字與價格排序，詳情頁提供 SKU 規格切換、庫存狀態與收藏功能。
- **購物車、結帳與付款**：滑出式購物車抽屜、免運門檻進度、訪客購物車登入合併、發票設定、多元付款驗證與冪等下單（資料庫 `FOR UPDATE` 悲觀鎖確保高併發庫存一致性）。
- **優惠券與活動**：支援滿額現折、百分比上限折扣與免運券領取與結帳試算。
- **會員中心與訂單售後**：個人資料維護、地址簿、優惠券夾、收藏清單、歷史訂單追蹤、取消與退貨申請。
- **營運管理後台**：營運總覽儀表板、訂單審核出貨、商品與庫存管理、優惠券活動管理、首頁內容設定與會員權限管理。
- **雙角色認證安全**：採記憶體 `AccessToken` 與 `HttpOnly` Refresh Cookie 輪換機制，區分 `Member` 與 `Admin` 權限。

---

## 專案架構

```text
e-shop/
├── backend/
│   ├── src/
│   │   ├── EShop.Domain/               # 商品、購物車、訂單、優惠券與會員領域模型
│   │   ├── EShop.Application/          # 依資源能力垂直切分的 Features 與 Ports
│   │   ├── EShop.Infrastructure/       # EF Core Migrations、PostgreSQL Repository 與安全元件
│   │   └── EShop.Api/                  # REST API Controller、Middleware 與 Scalar 文件
│   └── tests/                          # 庫存併發、領域規則、反射架構與 API 整合測試
├── frontend/
│   └── src/
│       ├── api/                        # HTTP API 封裝
│       ├── components/                 # 共用 UI 控制項（badge/banner/button/card/dialog/input/state/tab/table/toast）
│       ├── core/                       # 基礎設施（config/http/i18n/router/toast/types/utils）
│       ├── layouts/                    # 前台與後台外框
│       └── modules/                    # 業務能力模組
│           ├── storefront/             # 首頁與即時搜尋（home / search）
│           ├── catalog/                # 商品列表與詳情（list / detail）
│           ├── cart/                   # 購物車抽屜與品項管理
│           ├── checkout/               # 結帳與發票設定
│           ├── payment/                # 付款方式與交易確認（method / confirm）
│           ├── promotion/              # 優惠活動與領券中心
│           ├── order/                  # 歷史訂單列表與詳情（list / detail）
│           ├── member/                 # 會員資料、地址、票券、收藏與登入階段
│           ├── login/ / register/      # 會員登入與註冊
│           └── admin/                  # 後台 6 大營運管理能力（overview/orders/products/promotions/content/members）
└── docs/                               # 規格書、架構決策與介面規範
```

---

## 快速啟動

### 環境需求

- Node.js `>= 22`
- .NET SDK `10.0`（本機執行後端時使用）
- Docker & Docker Compose（使用 Docker 啟動服務時需要）

### 1. Docker Compose 一鍵啟動（PostgreSQL 16 + .NET 10 API + Nginx 前端）

```bash
cp .env.example .env
docker compose up -d --build
```

- 前台網站：`http://localhost:8089`
- 後端 API 文件：`http://localhost:5081/scalar/v1`

### 2. 純前端本機預覽（免啟動資料庫，內建開發期 Mock）

```bash
npm run dev:frontend:mock
```

開啟 `http://localhost:5173`，可透過頁面註冊功能建立會員帳號。正式建置會自動排除所有開發期 Mock 程式碼。

---

## 測試與驗證

```bash
npm run verify             # 全專案整合檢查（i18n、靜態檢查、Lint、型別、前後端測試與正式建置）
npm run verify:frontend    # 前端完整驗證
npm run test:frontend:unit # 前端 Vitest 單元測試
npm run test:backend       # 後端 xUnit 單元、架構與整合測試
```

---

## 相關文件

- [產品規格書](./docs/SPEC.md)
- [架構決策紀錄](./docs/DECISIONS.md)
- [REST API 規格](./docs/contracts/api-contract.md)
- [視覺樣式規範](./docs/contracts/design-tokens.md)
