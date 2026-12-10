
using MES.API.DTOs;

namespace MES.API.Services.Interfaces
{
    public interface IDashboardService
    {
        // 查詢首頁儀表板統計資料
        Task<DashboardSummaryDto> GetDashboardSummary();
    }
}
