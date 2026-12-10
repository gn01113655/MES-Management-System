# Phase 6-3-3：API Controller 權限政策套用

本次修改依照既有 35 項 Permission Policy，替 MES API Controllers 的業務 Action 加上 `[Authorize(Policy = "...")]`。

- 保留 Phase 6-3-1 全域 JWT FallbackPolicy。
- 保留 Phase 6-3-2 的 35 項 Policy。
- 保留 WorkOrderController 原有的權限標註。
- SecurityManagementController 保留原有 Admin 角色限制，並增加對應的 Users/Permissions/Roles Policy。
- AuthController 的 setup-status、bootstrap、login 保留 AllowAnonymous。
- 不修改資料庫、資料表、Migration、連線字串、JWT 金鑰或業務資料。
- Hello/Test/WeatherForecast 診斷端點也加上對應的最低限度政策。

## 安裝
1. 備份目前 MES.API 專案。
2. 解壓縮並覆蓋 MES.API 專案來源檔。
3. 保留原本 appsettings.json 與 appsettings.Development.json。
4. Visual Studio 執行 Clean Solution、Rebuild Solution。
5. 先測試未登入 API 為 401，再以不同角色測試允許/拒絕的 API。

## 權限設計備註
少數功能沒有完全一對一的獨立權限代碼（例如產品庫存收發、缺陷原因維護、製程主檔查詢），本版本使用既有最接近的權限代碼，不新增資料庫權限。請於驗收時特別測試各角色實際使用需求。
