# MES.API Phase 6-3-2：完整權限政策

## 本階段修改
- 在 `Program.cs` 建立 35 項 Authorization Policy。
- 每項 Policy 都要求使用者已通過 JWT 驗證，並且具有相符的 `permission` Claim。
- 保留 Phase 6-3-1 的 `FallbackPolicy` 全域登入要求。
- 保留 AuthController 的公開端點 `[AllowAnonymous]` 設定。

## 本階段未修改
- 未修改資料庫、資料表、Migration 或任何資料。
- 未修改角色與權限種子資料。
- 未替其他 Controller 新增 Policy 屬性；這是 Phase 6-3-3 的工作。
- 未修改連線字串或 JWT 金鑰設定。

## 安裝
1. 先備份目前的 `MES.API` 專案。
2. 解壓縮本 ZIP，將 `MES.API/Program.cs` 覆蓋到原專案相同位置。
3. 若要整包覆蓋，請保留本機原有 `appsettings.json`、`appsettings.Development.json` 等設定檔。
4. 在 Visual Studio 執行 Clean Solution，再執行 Rebuild Solution。

## 驗收建議
- 確認專案可成功 Rebuild。
- 目前已套用的 WorkOrder 權限 Policy 應維持原有行為。
- 本階段只註冊 Policy，不代表所有 API 已套用權限；Controller 權限套用與逐項驗收將在 Phase 6-3-3 進行。

## 35 項 Policy
- `Dashboard.View`
- `Products.View`
- `Products.Create`
- `Products.Update`
- `Products.Delete`
- `BOM.View`
- `BOM.Manage`
- `WorkOrders.View`
- `WorkOrders.Create`
- `WorkOrders.Update`
- `WorkOrders.Cancel`
- `Production.Dispatch`
- `Production.Start`
- `Production.Report`
- `Production.Complete`
- `Quality.Inspect`
- `Quality.Specification.Manage`
- `Quality.Abnormality.View`
- `Quality.Abnormality.Manage`
- `Equipment.View`
- `Equipment.Manage`
- `Equipment.Fault.Manage`
- `Equipment.Maintenance.Manage`
- `Materials.View`
- `Materials.Manage`
- `Materials.Transactions.Manage`
- `Processes.Manage`
- `Reports.Production.View`
- `Reports.Quality.View`
- `Reports.Equipment.View`
- `Reports.Inventory.View`
- `Reports.WorkOrder.View`
- `Users.Manage`
- `Roles.Manage`
- `Permissions.Manage`
