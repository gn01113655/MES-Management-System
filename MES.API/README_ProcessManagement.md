# 製程管理模組

## 功能
- 工作站基本資料：`api/process-management/workstations`
- 製程基本資料：`api/process-management/processes`
- 產品製程途程版本：`api/process-management/routings`
- 工單製程快照：建立工單時複製當時啟用途程
- 工單製程站點：`api/WorkOrder/{workOrderId}/routing-steps/{stepId}/start|complete`

## 資料表
`Workstations`、`Processes`、`ProductRoutings`、`ProductRoutingSteps`、`WorkOrderRoutingSteps`。

## 資料庫更新
本整合包新增 EF Core Entity 與 DbContext 設定，尚未附上由本機 EF Core 工具產生的 Migration。
在 Visual Studio 套件管理器主控台，預設專案選 `MES.API`，執行：

```powershell
Add-Migration AddProcessManagement
Update-Database
```

或使用命令列：

```powershell
dotnet ef migrations add AddProcessManagement
dotnet ef database update
```

## 使用順序
1. 建立工作站。
2. 建立製程，填寫標準工時（分鐘／件）。
3. 建立產品製程途程，依序選擇製程與工作站。
4. 建立工單。若產品有啟用途程，系統會把途程複製到工單快照；若尚未設定途程，仍可建立工單，但工單不會有製程站點。
5. 工單明細中依序開始、完成製程站點。前一站未完成不可開始下一站；同一工單同時只允許一個站點加工中。
6. 有製程快照的工單，必須完成所有站點才可登記工單完工。

## 版本原則
建立新的產品途程版本時，系統會自動遞增版本號並停用舊啟用版本。已建立工單的製程快照不會隨產品途程變更。
