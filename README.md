\# MES Management System｜製造執行系統



\## 專案介紹



本專案是一套以 ASP.NET Core 開發的製造執行系統（MES），整合生產管理、製程管理、品質管理、設備管理及庫存管理等功能。



透過 Web 化管理介面與 RESTful API，協助使用者管理製造現場的生產流程、工單進度、設備狀態及生產紀錄。



本專案作為個人作品集，展示 ASP.NET Core 後端開發、資料庫設計、API 開發及系統整合能力。



\## 系統展示



\- \*\*Web 系統：\*\* https://mes-web.runasp.net

\- \*\*API：\*\* https://mes-api.runasp.net



\## 使用技術



| 類別 | 技術 |

|---|---|

| 後端框架 | ASP.NET Core 8 |

| 程式語言 | C# |

| API | RESTful API |

| 前端 | ASP.NET Core MVC、HTML、CSS、JavaScript |

| ORM | Entity Framework Core |

| 資料庫 | Microsoft SQL Server |

| 身分驗證 | JWT |

| API 測試 | Swagger |

| 版本控制 | Git、GitHub |



\## 系統功能



\### 1. 基礎資料管理

\- 產品資料管理

\- 物料資料管理

\- BOM 物料清單

\- 製程資料管理

\- 工作站管理

\- 產品途程管理



\### 2. 生產管理

\- 生產工單管理

\- 工單派工

\- 生產開工

\- 生產報工

\- 良品與不良品數量紀錄

\- 工單進度與完工管理



\### 3. 品質管理

\- 不良原因管理

\- 生產品質紀錄

\- 不良品數量統計



\### 4. 設備管理

\- 設備基本資料管理

\- 設備狀態管理

\- 設備維護管理

\- 設備故障管理

\- 設備排程管理



\### 5. 庫存管理

\- 物料與庫存相關管理功能



\### 6. 系統管理

\- 使用者帳號管理

\- 角色與權限管理

\- JWT 身分驗證

\- 操作稽核紀錄（Audit Logs）



\### 7. 儀表板與生產資訊

\- 生產統計資訊

\- 生產看板

\- 生產進度追蹤



\## 系統架構



本系統採用前後端分離的開發方式，分為兩個獨立專案：



\- \*\*MES.API：\*\* 負責 RESTful API、商業邏輯、資料存取及身分驗證。

\- \*\*MES.Web：\*\* 負責 Web 使用者介面，透過 HTTP API 與後端溝通。

\- \*\*SQL Server：\*\* 儲存系統所需的製造、生產及管理資料。



\## 專案目錄



```text

MES/

├── MES.API/

│   └── ASP.NET Core Web API 專案

│

├── MES.Web/

│   └── ASP.NET Core MVC 專案

│

├── .gitignore

└── README.md

```



\## 部署環境



| 系統 | 部署網址 |

|---|---|

| MES Web | https://mes-web.runasp.net |

| MES API | https://mes-api.runasp.net |



\## 開發成果



本專案已完成主要 MES 功能模組開發與整合測試，包含：



\- 基礎資料建立與維護

\- 工單建立及派工流程

\- 生產開工與報工流程

\- 多製程生產流程測試

\- 良品及不良品資料紀錄

\- 設備管理與狀態測試

\- JWT 驗證與系統權限管理

\- Web 與 API 整合測試



\## GitHub Repository



https://github.com/gn01113655/MES-Management-System



\---



\*\*Project:\*\* MES Management System  

\*\*Framework:\*\* ASP.NET Core 8  

\*\*Language:\*\* C#  

\*\*Database:\*\* Microsoft SQL Server









\## 系統架構圖



```mermaid

flowchart TB

&#x20;   U\["使用者（Browser）"]



&#x20;   subgraph WEB\["MES.Web - ASP.NET Core MVC"]

&#x20;       W1\["MVC Controllers"]

&#x20;       W2\["Views / HTML / CSS / JavaScript"]

&#x20;       W3\["HTTP API Client"]

&#x20;   end



&#x20;   subgraph API\["MES.API - ASP.NET Core Web API"]

&#x20;       A1\["API Controllers"]

&#x20;       A2\["Business Logic"]

&#x20;       A3\["JWT Authentication / Authorization"]

&#x20;       A4\["Entity Framework Core"]

&#x20;   end



&#x20;   DB\[("Microsoft SQL Server")]



&#x20;   U --> WEB

&#x20;   W1 --> W2

&#x20;   W1 --> W3

&#x20;   W3 <-->|"HTTP / RESTful API"| A1

&#x20;   A1 --> A2

&#x20;   A2 --> A3

&#x20;   A2 --> A4

&#x20;   A4 --> DB

```

## 系統操作畫面展示

以下為 MES 系統實際開發與部署後的操作畫面。

### 1. 生產管理

**生產戰情看板**

![MES Dashboard](docs/screenshots/02-dashboard.png)

**工單管理**

![MES Work Orders](docs/screenshots/03-work-orders.png)

**生產作業與報工**

![MES Production Reporting](docs/screenshots/04-production.png)

### 2. 設備管理

![MES Equipment Management](docs/screenshots/05-equipment.png)

### 3. 品質管理

**IPQC 檢驗規格與檢驗紀錄**

![MES Quality Inspection](docs/screenshots/06-quality.png)

### 4. 庫存管理

**物料異動紀錄**

![MES Inventory Transactions](docs/screenshots/07-inventory.png)

### 5. 系統管理

**使用者帳號與角色管理**

![MES User Management](docs/screenshots/08-user-management.png)
