# Phase 6-3-4：生產報工權限精確化

## 修改內容
僅調整 `Controllers/ProductionReportingController.cs` 的兩個 Action 權限政策：

- `POST /api/production-reporting/start`：由 `Production.Report` 改為 `Production.Start`
- `POST /api/production-reporting/{id}/complete`：由 `Production.Report` 改為 `Production.Complete`

保留以下設定：
- `GET /api/production-reporting`：`Production.Report`
- `GET /api/production-reporting/{id}`：`Production.Report`
- `POST /api/production-reporting/{id}/cancel`：`Production.Report`（取消報工的專屬權限規則尚未另行定義，故不擅自更動）

## 未修改
- 未修改資料庫、資料表、Migration 或任何資料
- 未修改其他 Controller、Policy 定義、JWT 設定或應用程式設定

## 套用方式
1. 備份目前 MES.API 專案。
2. 解壓縮本 ZIP，將 `MES.API` 專案檔案覆蓋至原專案。
3. 保留原本的 `appsettings.json` 與 `appsettings.Development.json`，不要覆蓋本機設定。
4. Visual Studio 執行 Clean Solution，再 Rebuild Solution。
5. 編譯成功後，再使用各角色 Token 測試對應端點。

本修改僅完成原始碼調整與靜態檢查；需由使用者在本機執行 .NET 編譯及 API 驗收。
