# 工單管理模組

## 功能
- 建立工單時依當下 BOM 建立物料需求快照；不扣庫存。
- 領料時扣減 MaterialStocks，並寫入 MaterialTransactions（OUT + WorkOrderNo）。
- 耗用登記只更新工單物料的 ConsumedQuantity，不重複扣庫存。
- 完工支援分批登記，累計不可超過 PlannedQuantity。
- 取消工單時，將 `IssuedQuantity - ConsumedQuantity - ReturnedQuantity` 作為退料量，更新庫存並新增 IN 異動紀錄。原領料紀錄不刪除。
- 已完工工單不可取消；工單採狀態取消，不實體刪除。

## API
- GET `/api/WorkOrder`
- GET `/api/WorkOrder/{id}`
- POST `/api/WorkOrder`
- POST `/api/WorkOrder/{id}/issue` `{ "materialCode":"M002", "quantity":10 }`
- POST `/api/WorkOrder/{id}/consume` `{ "materialCode":"M002", "quantity":8 }`
- POST `/api/WorkOrder/{id}/complete` `{ "completedQuantity":20 }`
- POST `/api/WorkOrder/{id}/cancel`

## 資料庫
新增 WorkOrders、WorkOrderMaterials，MaterialTransactions 新增 nullable WorkOrderNo。
執行 `dotnet ef database update` 套用 `20261119100000_AddWorkOrderManagement`。
若專案目前的 EF Core migration snapshot 尚未包含本次模型，請在 Visual Studio 套件管理器主控台確認 migration 狀態；不要重複新增資料表。手動部署可參考 `Migrations/WorkOrderManagement_Manual.sql`。

## 狀態
Planned=未開始、InProgress=生產中、Completed=已完工、Cancelled=已取消。
