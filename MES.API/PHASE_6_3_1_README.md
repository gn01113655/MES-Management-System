# Phase 6-3-1：全域 JWT 登入保護

## 本次修改
- `Program.cs`：設定 `AuthorizationOptions.FallbackPolicy`，預設要求已驗證使用者。
- `Controllers/AuthController.cs`：在 `setup-status`、`bootstrap`、`login` 三個公開端點明確加上 `[AllowAnonymous]`。

## 不在本階段範圍
- 未新增或修改資料庫資料表、資料、Migration 或 SQL。
- 未修改既有業務 Controller 的細部權限政策。
- 未修改 JWT 簽發內容或角色／權限資料。

## 安裝與驗收
1. 備份目前 MES.API 專案。
2. 將本 ZIP 的 `MES.API` 專案內容覆蓋到原專案（保留自己的 `appsettings*.json` 設定檔，尤其是連線字串與正式環境金鑰）。
3. Visual Studio 執行 Clean，再執行 Rebuild。
4. 啟動 API，先不要在 Swagger 設定 Bearer Token。
5. 呼叫 `GET /api/WorkOrder`，預期 HTTP 401。
6. 呼叫 `GET /api/auth/setup-status`，預期 HTTP 200。
7. 使用既有帳號呼叫 `POST /api/auth/login`，預期 HTTP 200 並取得 JWT。
8. 在 Swagger Authorize 輸入登入取得的 JWT，再呼叫 `GET /api/WorkOrder`，依帳號權限預期 HTTP 200。
9. 使用 Operator Token 呼叫 `POST /api/WorkOrder`，預期 HTTP 403（權限不足，不是未登入）。

注意：系統已建立 Admin 帳號，不要再次呼叫 `POST /api/auth/bootstrap`；該端點雖允許匿名請求，但系統已有使用者時應回傳 HTTP 409。
