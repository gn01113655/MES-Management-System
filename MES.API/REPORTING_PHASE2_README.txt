品質與良率分析報表 - 第二階段更新

新增：
- Controllers/QualityAnalysisController.cs -> GET /api/quality-analysis?startDate=yyyy-MM-dd&endDate=yyyy-MM-dd
- DTOs/QualityAnalysisDtos.cs
- Services/QualityAnalysisService.cs
- Program.cs 已註冊 QualityAnalysisService

沿用既有 MESDB，不新增資料表、不需 Migration。請將更新內容合併至原 MES.API 專案，保留 appsettings.json 與原連線設定。
