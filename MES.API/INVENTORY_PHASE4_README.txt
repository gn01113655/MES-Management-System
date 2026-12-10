庫存與物料分析 - 第四階段更新

新增：
- Controllers/InventoryAnalysisController.cs -> GET /api/inventory-analysis?startDate=yyyy-MM-dd&endDate=yyyy-MM-dd
- DTOs/InventoryAnalysisDtos.cs
- Services/InventoryAnalysisService.cs
- Program.cs 註冊 InventoryAnalysisService

資料來源：Materials、MaterialStocks、MaterialTransactions、WorkOrderMaterials。
不新增資料表、不需 Migration。

統計口徑：
- 目前庫存與安全庫存：MaterialStocks 目前快照。
- 期間 IN / OUT / ADJUST：依 MaterialTransactions.TransactionDate 統計。
- 工單領用/耗用/退料：WorkOrderMaterials 現有累計欄位，不帶日期欄位，因此不納入日期區間。
- 不同計量單位分開彙總，避免將 PCS、KG、M 等單位直接相加。
- 目前 Material 沒有單位成本、也沒有每日庫存快照，因此不計算庫存金額、庫存週轉率或週轉天數。
- 未建立 MaterialStock 的物料不會直接當成零庫存或列為低庫存。

請合併至原 MES.API 專案，保留 appsettings.json 與原資料庫連線設定。
