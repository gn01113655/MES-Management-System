
using MES.API.Data;
using MES.API.DTOs;
using MES.API.Exceptions;
using MES.API.Models;
using MES.API.Repositories.Interfaces;
using MES.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace MES.API.Services
{
    public class ProductionService : IProductionService
    {
        private readonly IProductionRepository _productionRepository;
        private readonly IProductRepository _productRepository;
        private readonly MESDbContext _context;

        public ProductionService(
            IProductionRepository productionRepository,
            IProductRepository productRepository,
            MESDbContext context)
        {
            _productionRepository = productionRepository;
            _productRepository = productRepository;
            _context = context;
        }

        // 新增生產報工
        public async Task<ProductionReportResponseDto> CreateProductionReport(
            ProductionReportCreateDto dto)
        {
            // 1. 確認產品是否存在
            var product = await _productRepository
                .GetProductById(dto.ProductCode);

            if (product == null)
            {
                throw new BusinessException(
                    "產品不存在，無法建立生產報工！", 404);
            }

            // 2. 建立生產報工 Entity
            var productionReport = new ProductionReport
            {
                ProductCode = dto.ProductCode,
                ReportDate = dto.ReportDate,
                ProductionQuantity = dto.ProductionQuantity
            };

            // 3. 儲存資料
            var result = await _productionRepository
                .CreateProductionReport(productionReport);

            // 4. 回傳 DTO
            return new ProductionReportResponseDto
            {
                Id = result.Id,
                ProductCode = result.ProductCode,
                ReportDate = result.ReportDate,
                ProductionQuantity = result.ProductionQuantity
            };
        }

        // 查詢單筆生產報工
        public async Task<ProductionReportResponseDto?>
            GetProductionReportById(int id)
        {
            var report = await _productionRepository
                .GetProductionReportById(id);

            if (report == null)
            {
                return null;
            }

            return new ProductionReportResponseDto
            {
                Id = report.Id,
                ProductCode = report.ProductCode,
                ReportDate = report.ReportDate,
                ProductionQuantity = report.ProductionQuantity
            };
        }

        // 查詢所有生產報工
        public async Task<List<ProductionReportResponseDto>>
            GetAllProductionReports()
        {
            var reports = await _productionRepository
                .GetAllProductionReports();

            return reports.Select(report =>
                new ProductionReportResponseDto
                {
                    Id = report.Id,
                    ProductCode = report.ProductCode,
                    ReportDate = report.ReportDate,
                    ProductionQuantity = report.ProductionQuantity
                }).ToList();
        }

        // 新增完工紀錄
        public async Task<ProductionCompletionResponseDto>
            CreateProductionCompletion(ProductionCompletionCreateDto dto)
        {
            // 使用 Serializable 避免同一報工同時發生超量回報
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                // 1. 查詢原始生產報工
                var report = await _productionRepository
                    .GetProductionReportById(dto.ProductionReportId);

                if (report == null)
                {
                    throw new BusinessException(
                        "找不到指定的生產報工紀錄！", 404);
                }

                // 2. 檢查完工數量
                if (dto.CompletedQuantity <= 0)
                {
                    throw new BusinessException(
                        "完工數量必須大於 0！", 400);
                }

                // 3. 查詢目前累計完工數量
                var totalCompleted = await _productionRepository
                    .GetTotalCompletedQuantity(dto.ProductionReportId);

                // 4. 確認累計完工數量不可超過報工數量
                if (totalCompleted + dto.CompletedQuantity >
                    report.ProductionQuantity)
                {
                    throw new BusinessException(
                        "累計完工數量不可超過原始報工數量！", 409);
                }

                // 5. 建立完工紀錄
                var completion = new ProductionCompletion
                {
                    ProductionReportId = dto.ProductionReportId,
                    CompletionDate = dto.CompletionDate,
                    CompletedQuantity = dto.CompletedQuantity
                };

                // 6. 儲存完工紀錄
                var result = await _productionRepository
                    .CreateProductionCompletion(completion);

                // 7. 提交交易
                await transaction.CommitAsync();

                // 8. 回傳 DTO
                return new ProductionCompletionResponseDto
                {
                    Id = result.Id,
                    ProductionReportId = result.ProductionReportId,
                    CompletionDate = result.CompletionDate,
                    CompletedQuantity = result.CompletedQuantity
                };
            }
            catch
            {
                // 發生錯誤，回復資料庫交易
                await transaction.RollbackAsync();

                throw;
            }
        }

        // 查詢指定報工的完工紀錄
        public async Task<List<ProductionCompletionResponseDto>>
            GetCompletionsByReportId(int productionReportId)
        {
            var completions = await _productionRepository
                .GetCompletionsByReportId(productionReportId);

            return completions.Select(completion =>
                new ProductionCompletionResponseDto
                {
                    Id = completion.Id,
                    ProductionReportId = completion.ProductionReportId,
                    CompletionDate = completion.CompletionDate,
                    CompletedQuantity = completion.CompletedQuantity
                }).ToList();
        }
    }
}
