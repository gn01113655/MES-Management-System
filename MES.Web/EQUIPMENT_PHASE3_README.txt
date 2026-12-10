設備績效分析 - 第三階段更新

本階段更新既有設備分析畫面與 DTO：
- MES.Web/Models/EquipmentAnalysisDtos.cs
- MES.Web/Views/EquipmentAnalysis/Index.cshtml

頁面新增 OEE 總覽、OEE 組成、設備 OEE 比較圖、設備保養完成統計，並保留原本日期/設備篩選、稼動率、故障停機、MTBF、MTTR 與費用資訊。

請合併至原 MES.Web 專案。此更新包以最初提供的 MES.Web 原始 ZIP 為基底，並包含第一階段生產報表與第二階段品質報表更新。保留 appsettings.json 與原連線設定。
