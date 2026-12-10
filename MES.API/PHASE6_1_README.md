# Phase 6-1：登入與登出

## 本階段內容
- API：`GET /api/auth/setup-status`、`POST /api/auth/bootstrap`、`POST /api/auth/login`。
- WEB：登入、首次建立管理員、登出；使用 ASP.NET Core Cookie Authentication。
- 密碼使用 ASP.NET Core PasswordHasher 雜湊，不儲存明碼。
- WEB 預設採登入後才能進入頁面；登入 Cookie 為 HttpOnly、Secure、SameSite=Lax，8 小時滑動期限。
- 首位管理員透過首次設定流程建立，至少 12 字元密碼；資料庫已有任一使用者後，bootstrap 會拒絕再次建立。

## 資料庫安裝（只執行一次）
1. 備份 MESDB。
2. 在 SSMS 連線到 `ACER-ASPIRE5\MINIMES`，選擇 `MESDB`。
3. 開啟並執行 `Security_Phase6_1_Setup.sql`。
4. 確認新增 `SystemUsers`、`SystemRoles`、`SystemUserRoles`、`SystemAuditLogs` 四張表。既有 MES 表不會被修改。
5. 啟動 API，再啟動 WEB。
6. 開啟 WEB，選擇「首次使用？建立系統管理員」，設定帳號、顯示名稱及至少 12 字元密碼。
7. 建立成功後回登入頁登入。

## 注意事項
- 本階段先完成 WEB 登入狀態及帳號密碼驗證；API JWT 與 API 各端點角色授權安排在 6-3。
- 角色資料已建立並預置 Admin、Supervisor、Operator；角色管理 UI 與細部權限在 6-2。
- SystemAuditLogs 資料表已預留；完整操作紀錄寫入在 6-4。
- 請勿將正式密碼寫入 appsettings.json 或提交到 Git。正式部署需使用 HTTPS。
