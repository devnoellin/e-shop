# e-shop｜REST API 規格（v1）

所有端點統一回傳封裝格式：
```json
{
  "success": true,
  "data": {},
  "error": null,
  "traceId": "string"
}
```

## 1. 認證（Auth — `/api/v1/auth`）
認證採 **In-Memory AccessToken + HttpOnly Refresh Cookie** 架構：Access Token 僅回傳於 JSON payload 供前端存於記憶體；Refresh Token 經 SHA-256 雜湊後落庫，並僅透過 `HttpOnly; SameSite=Lax; Path=/api/v1/auth` Cookie（名稱 `eshop_rt`，HTTPS 環境自動附帶 `Secure`）傳遞，絕不外露於 JSON 回應。

| 方法 | 路徑 | 權限 | 說明 |
| :--- | :--- | :--- | :--- |
| `GET` | `/auth/session-status` | Public | 檢查是否攜帶 `eshop_rt` HttpOnly Cookie，回傳 `{ hasSession }` |
| `POST` | `/auth/register` | Public | 註冊新會員並發放首購優惠券，寫入 `eshop_rt` HttpOnly Cookie，回傳 `{ accessToken, expiresAt, user }` |
| `POST` | `/auth/login` | Public | Email/密碼登入，寫入 `eshop_rt` HttpOnly Cookie，回傳 `{ accessToken, expiresAt, user }` |
| `POST` | `/auth/refresh` | Public | 讀取 `eshop_rt` Cookie 輪換新 Refresh Cookie 與 Access Token；無效或重放則清除 Cookie 並回傳 `401` |
| `POST` | `/auth/logout` | Public | 撤銷 `eshop_rt` Cookie 對應之 Refresh Token 並清除 Cookie（Access Token 過期亦可安全登出） |
| `GET` | `/auth/me` | Auth | 取得目前登入會員檔案與角色 |

## 2. 首頁策展（Storefront — `/api/v1/storefront`）
| 方法 | 路徑 | 權限 | 說明 |
| :--- | :--- | :--- | :--- |
| `GET` | `/storefront/home` | Public | 一次回傳啟用中的 `marquees`、`banners`、`categories`、`featuredProducts`、`highlightCoupons` |

## 3. 商品目錄（Catalog — `/api/v1/products`）
| 方法 | 路徑 | 權限 | 說明 |
| :--- | :--- | :--- | :--- |
| `GET` | `/products` | Public | 支援 `category`、`keyword`、`sort`（`newest` / `price_asc` / `price_desc` / `popular`）、`minPrice`、`maxPrice` |
| `GET` | `/products/{slug}` | Public | 取得商品詳情、多規格 SKU 庫存與相關商品 |
| `GET` | `/products/categories` | Public | 取得全部商品分類 |

## 4. 購物車（Cart — `/api/v1/cart`）
| 方法 | 路徑 | 權限 | 說明 |
| :--- | :--- | :--- | :--- |
| `GET` | `/cart` | Auth | 取得目前會員購物車明細與小計 |
| `POST` | `/cart/items` | Auth | 加入商品 `{ productId, variantId, quantity }` |
| `PUT` | `/cart/items/{variantId}` | Auth | 更新數量 `{ quantity }`（0 則移除） |
| `DELETE` | `/cart/items/{variantId}` | Auth | 移除指定品項 |
| `POST` | `/cart/merge` | Auth | 登入後將訪客本地購物車項目批次合併至會員購物車 |

## 5. 優惠券與試算（Promotions — `/api/v1/promotions`）
| 方法 | 路徑 | 權限 | 說明 |
| :--- | :--- | :--- | :--- |
| `GET` | `/promotions/coupons` | Public/Auth | 取得公開可領取優惠券列表（登入時附帶 `isClaimed` 狀態） |
| `POST` | `/promotions/coupons/{code}/claim` | Auth | 領取指定優惠券至會員錢包 |
| `POST` | `/promotions/preview` | Auth | 試算購物車套用指定優惠碼後的 `subtotal`、`discountAmount`、`shippingFee`、`grandTotal` |

## 6. 訂單與結帳（Orders — `/api/v1/orders`）
| 方法 | 路徑 | 權限 | 說明 |
| :--- | :--- | :--- | :--- |
| `POST` | `/orders` | Auth | 結帳建單（Header 帶 `Idempotency-Key`，Body 含收件資訊、付款方式、選用 `couponCode` 與電子發票欄位） |
| `GET` | `/orders` | Auth | 取得目前會員歷史訂單列表 |
| `GET` | `/orders/{orderNumber}` | Auth | 取得單筆訂單明細 |
| `POST` | `/orders/{orderNumber}/cancel` | Auth | 取消待處理訂單並回補庫存 |
| `POST` | `/orders/{orderNumber}/return` | Auth | 會員對已出貨／已完成訂單提交退貨申請 `{ reason, note }` |

## 7. 會員中心（Members — `/api/v1/members`）
| 方法 | 路徑 | 權限 | 說明 |
| :--- | :--- | :--- | :--- |
| `PUT` | `/members/profile` | Auth | 更新顯示名稱與電話 |
| `POST` | `/members/password` | Auth | 變更密碼 |
| `GET` | `/members/addresses` | Auth | 取得收件地址簿 |
| `POST` | `/members/addresses` | Auth | 新增收件地址 |
| `DELETE` | `/members/addresses/{id}` | Auth | 刪除收件地址 |
| `GET` | `/members/coupons` | Auth | 取得我的優惠券錢包（未使用／已使用／已過期） |
| `GET` | `/members/wishlist` | Auth | 取得收藏商品列表 |
| `POST` | `/members/wishlist/{productId}/toggle` | Auth | 切換商品收藏狀態 |

## 8. 後台管理（Admin — `/api/v1/admin`，需 `Admin` 角色）
| 方法 | 路徑 | 說明 |
| :--- | :--- | :--- |
| `GET` | `/admin/overview` | 營運 KPI、低庫存警示、近期訂單 |
| `GET` / `PUT` | `/admin/members` / `/admin/members/{id}` | 會員列表、啟停狀態與角色切換 |
| `GET` / `POST` / `PUT` | `/admin/products` / `/admin/products/{id}` | 商品上下架、價格與 SKU 庫存維護 |
| `GET` / `POST` / `PUT` | `/admin/coupons` / `/admin/coupons/{id}` | 優惠券建立、折扣規則與啟停管理 |
| `GET` / `PUT` | `/admin/orders` / `/admin/orders/{orderNumber}/status` | 訂單查詢與出貨／完成狀態流轉 |
| `POST` | `/admin/orders/{orderNumber}/return/{approve\|reject}` | 後台審核退貨申請（核准時自動悲觀鎖回補商品庫存並轉為 `Refunded`） |
| `GET` / `POST` / `PUT` / `DELETE` | `/admin/marquees` & `/admin/banners` | 首頁跑馬燈公告與主視覺輪播廣告管理 |
