# e-shop｜架構決策紀錄（ADR）

## ADR-001：低飽和畫廊雜誌風格與 1px 細格線排版

- **決策**：採用建築純白底色（`#FAFAFA`）、純白卡片（`#FFFFFF`）、柔麻石色（`#F2EFE9`）、1px 細格線（`#E5E2DC`）、溫潤墨炭主色（`#262422`）與克制赤陶紅點綴（`#8F3A32`），搭配高留白與非對稱格線佈局。
- **理由**：相較傳統電商的重陰影與高飽和促銷視覺，1px 細格線與低飽和中性色調更能突顯商品攝影與資訊層級，並維持長時間瀏覽的閱讀舒適度。

## ADR-002：能力導向前端模組、控制項分類元件庫與單向分層

- **決策**：前端業務模組依能力切分——單一能力置於 `src/modules/<capability>/`（`cart`、`checkout`、`promotion`、`login`、`register`），同一領域包含多項獨立能力時採兩層目錄 `src/modules/<domain>/<capability>/`（`storefront/{home,search}`、`catalog/{list,detail}`、`payment/{method,confirm}`、`member/{session,center,profile,coupons,addresses,wishlist}`、`order/{list,detail}`、`admin/{overview,members,products,promotions,content,orders}`）。跨模組純 UI 控制項依類型置於 `src/components/<controlType>/` 並採直接檔案匯入；HTTP 封裝集中於 `src/api/*Api.ts`；前端單元測試統一置於 `frontend/tests/`。
- **理由**：透過「1 主視圖 : 1 Store : 1 Action」的單向分層降低模組耦合，避免單一大型目錄與巨型 Store 膨脹；搭配 ESLint 與靜態檢查腳本確保 View 與 Store 不直接呼叫 API，且正式建置可完全排除 `src/mocks/`。

## ADR-003：記憶體 Access Token 搭配 HttpOnly Refresh Cookie 與 RBAC 角色分流

- **決策**：Access Token 僅保存於前端記憶體（效期 30 分鐘），Refresh Token 經 SHA-256 雜湊後持久化於 PostgreSQL（效期 14 天）並僅透過 `HttpOnly; SameSite=Lax` Cookie 傳遞與輪換；角色分為 `Member` 與 `Admin`。
- **理由**：降低權杖存於瀏覽器儲存空間的 XSS 外洩風險，兼顧無狀態 API 效能與登出撤銷可控性，並為管理後台提供前後端雙重授權保護。

## ADR-004：結帳庫存扣減與優惠券核銷採悲觀鎖、樂觀鎖與冪等鍵

- **決策**：`CheckoutCoordinator` 在資料庫交易內按 `ProductVariant.Id` 升冪排序以 PostgreSQL `FOR UPDATE` 鎖定庫存列，同時搭配 `Version` 欄位樂觀鎖與 `Order.IdempotencyKey` 唯一索引。
- **理由**：確保高併發下單時庫存扣減一致且不發生死鎖，避免優惠券重複核銷與重複送單產生重複訂單。

## ADR-005：開發期 Mock 隔離與正式建置零殘留

- **決策**：僅在 `import.meta.env.DEV && __APP_ENABLE_MOCK__` 條件下動態載入 `src/mocks/mockHttpAdapter.ts`，正式建置經由 Vite Build Guard 與 `verify-all.mjs` 雙重驗證零 Mock 殘留。
- **理由**：支援無後端相依的快速本機開發預覽，同時確保正式產出物僅呼叫真實後端 API。
