
using MES.API.DTOs;

namespace MES.API.Services.Interfaces
{
    public interface IProductionService
    {
        // 新增生產報工
        Task<ProductionReportResponseDto> CreateProductionReport(
            ProductionReportCreateDto dto);

        // 查詢單筆生產報工
        Task<ProductionReportResponseDto?> GetProductionReportById(int id);

        // 查詢所有生產報工
        Task<List<ProductionReportResponseDto>> GetAllProductionReports();

        // 新增完工紀錄
        Task<ProductionCompletionResponseDto> CreateProductionCompletion(
            ProductionCompletionCreateDto dto);

        // 查詢指定報工的完工紀錄
        Task<List<ProductionCompletionResponseDto>> GetCompletionsByReportId(
            int productionReportId);
    }
}
