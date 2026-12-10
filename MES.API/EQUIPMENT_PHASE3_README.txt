設備績效分析 - 第三階段更新

本階段更新既有設備分析 API，不新增 Controller / Service，也不新增資料表。

更新檔：
- MES.API/DTOs/EquipmentAnalysisDtos.cs
- MES.API/Services/EquipmentAnalysisService.cs

新增回傳欄位：
- OeeAvailabilityRate / OeePerformanceRate / OeeQualityRate / OeeRate
- OeeDataStatus
- MaintenanceCount / CompletedMaintenanceCount
- 設備明細的相同 OEE 與保養欄位

OEE 推估口徑：
- 可用率 = 實際運轉時間 / 派工預計時間
- 績效率 = 製程標準工時 × 完成報工數量 / 實際運轉時間
- 良品率 = 良品數 / (良品數 + 不良品數)
- OEE = 可用率 × 績效率 × 良品率

僅在排定工時、實際運轉時間、完成報工數量、有效製程標準工時均具備時回傳 OEE；否則 OEE 為 null，並提供資料不足說明。此值為依現有 MES 資料推估，不是 PLC / 設備控制器實測 OEE。

不需要 Migration。請合併到原 MES.API 專案，保留 appsettings.json 與原資料庫連線設定。
