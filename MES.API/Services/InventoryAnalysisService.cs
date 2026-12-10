using MES.API.Data;
using MES.API.DTOs;
using Microsoft.EntityFrameworkCore;

namespace MES.API.Services;

/// <summary>
/// 庫存與物料分析。現有資料表僅保存目前庫存、異動數量及工單物料領用/耗用/退料，
/// 沒有單位成本或每日庫存快照，因此不計算庫存金額、週轉率或週轉天數。
/// </summary>
public class InventoryAnalysisService
{
    private readonly MESDbContext _db;
    public InventoryAnalysisService(MESDbContext db) => _db = db;

    public async Task<InventoryAnalysisDto> GetAsync(DateTime start, DateTime end)
    {
        var endExclusive = end.Date.AddDays(1);

        var materials = await _db.Materials.AsNoTracking()
            .Where(x => x.IsActive)
            .OrderBy(x => x.MaterialCode)
            .Select(x => new
            {
                x.MaterialCode, x.MaterialName, x.Specification, x.Unit, x.MaterialType
            }).ToListAsync();

        var materialCodes = materials.Select(x => x.MaterialCode).ToList();
        var stocks = await _db.MaterialStocks.AsNoTracking()
            .Where(x => materialCodes.Contains(x.MaterialCode))
            .ToDictionaryAsync(x => x.MaterialCode, x => new { x.Quantity, x.SafetyStock });

        var transactions = await _db.MaterialTransactions.AsNoTracking()
            .Where(x => x.TransactionDate >= start.Date && x.TransactionDate < endExclusive)
            .Select(x => new { x.MaterialCode, x.TransactionType, x.Quantity, x.TransactionDate })
            .ToListAsync();

        var workOrderMaterials = await _db.WorkOrderMaterials.AsNoTracking()
            .Select(x => new { x.MaterialCode, x.IssuedQuantity, x.ConsumedQuantity, x.ReturnedQuantity })
            .ToListAsync();

        var result = new InventoryAnalysisDto
        {
            StartDate = start.Date,
            EndDate = end.Date,
            MaterialCount = materials.Count,
            TransactionCount = transactions.Count,
            InventoryValue = null,
            InventoryValueStatus = "目前 Material 未保存單位成本，無法計算庫存金額、庫存週轉率及週轉天數"
        };

        var byMaterial = transactions.GroupBy(x => x.MaterialCode).ToDictionary(
            g => g.Key,
            g => new
            {
                In = g.Where(x => x.TransactionType == "IN").Sum(x => x.Quantity),
                Out = g.Where(x => x.TransactionType == "OUT").Sum(x => x.Quantity),
                Adjust = g.Where(x => x.TransactionType == "ADJUST").Sum(x => x.Quantity)
            });

        foreach (var item in materials)
        {
            var hasStock = stocks.TryGetValue(item.MaterialCode, out var stock);
            var stockQty = hasStock ? stock!.Quantity : 0m;
            var safety = hasStock ? stock!.SafetyStock : 0m;
            byMaterial.TryGetValue(item.MaterialCode, out var tx);
            result.Materials.Add(new InventoryMaterialRowDto
            {
                MaterialCode = item.MaterialCode,
                MaterialName = item.MaterialName,
                Specification = item.Specification ?? "",
                Unit = item.Unit,
                MaterialType = item.MaterialType,
                OnHandQuantity = stockQty,
                SafetyStock = safety,
                PeriodInboundQuantity = tx?.In ?? 0m,
                PeriodOutboundQuantity = tx?.Out ?? 0m,
                PeriodAdjustmentQuantity = tx?.Adjust ?? 0m,
                IsLowStock = stocks.ContainsKey(item.MaterialCode) && stockQty <= safety
            });
        }

        result.LowStockMaterials = result.Materials.Where(x => x.IsLowStock)
            .OrderBy(x => x.OnHandQuantity - x.SafetyStock)
            .Select(x => new LowStockMaterialDto
            {
                MaterialCode = x.MaterialCode,
                MaterialName = x.MaterialName,
                Unit = x.Unit,
                OnHandQuantity = x.OnHandQuantity,
                SafetyStock = x.SafetyStock,
                ShortageQuantity = Math.Max(0m, x.SafetyStock - x.OnHandQuantity)
            }).ToList();
        result.LowStockCount = result.LowStockMaterials.Count;

        result.UnitSummaries = materials.GroupBy(x => x.Unit).OrderBy(g => g.Key)
            .Select(g =>
            {
                var codesInUnit = g.Select(x => x.MaterialCode).ToHashSet();
                var unitTransactions = transactions.Where(x => codesInUnit.Contains(x.MaterialCode)).ToList();
                var unitWorkOrderMaterials = workOrderMaterials.Where(x => codesInUnit.Contains(x.MaterialCode)).ToList();
                return new InventoryUnitSummaryDto
                {
                    Unit = g.Key,
                    OnHandQuantity = g.Sum(x => stocks.TryGetValue(x.MaterialCode, out var stock) ? stock.Quantity : 0m),
                    SafetyStock = g.Sum(x => stocks.TryGetValue(x.MaterialCode, out var stock) ? stock.SafetyStock : 0m),
                    InboundQuantity = unitTransactions.Where(x => x.TransactionType == "IN").Sum(x => x.Quantity),
                    OutboundQuantity = unitTransactions.Where(x => x.TransactionType == "OUT").Sum(x => x.Quantity),
                    AdjustmentQuantity = unitTransactions.Where(x => x.TransactionType == "ADJUST").Sum(x => x.Quantity),
                    IssuedQuantity = unitWorkOrderMaterials.Sum(x => x.IssuedQuantity),
                    ConsumedQuantity = unitWorkOrderMaterials.Sum(x => x.ConsumedQuantity),
                    ReturnedQuantity = unitWorkOrderMaterials.Sum(x => x.ReturnedQuantity)
                };
            }).ToList();

        result.DailyTrend = transactions.GroupBy(x => new { Date = x.TransactionDate.Date, x.MaterialCode })
            .Select(g => new { g.Key.Date, g.Key.MaterialCode,
                Unit = materials.FirstOrDefault(m => m.MaterialCode == g.Key.MaterialCode)?.Unit ?? "",
                In = g.Where(x => x.TransactionType == "IN").Sum(x => x.Quantity),
                Out = g.Where(x => x.TransactionType == "OUT").Sum(x => x.Quantity),
                Adjust = g.Where(x => x.TransactionType == "ADJUST").Sum(x => x.Quantity) })
            .GroupBy(x => new { x.Date, x.Unit }).OrderBy(g => g.Key.Date).ThenBy(g => g.Key.Unit)
            .Select(g => new InventoryDailyTrendDto
            {
                Date = g.Key.Date, Unit = g.Key.Unit,
                InboundQuantity = g.Sum(x => x.In),
                OutboundQuantity = g.Sum(x => x.Out),
                AdjustmentQuantity = g.Sum(x => x.Adjust)
            }).ToList();

        return result;
    }
}
