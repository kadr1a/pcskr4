using Microsoft.EntityFrameworkCore;
using ProductionSystem.Data;
using ProductionSystem.Models;

namespace ProductionSystem.Services;

public class ProductionService(AppDbContext context)
{
    public double CalculateProductionMinutes(int productId, int quantity, int? lineId = null)
    {
        var product = context.Products.Find(productId)
            ?? throw new InvalidOperationException("Продукт не найден.");

        var efficiency = 1.0f;
        if (lineId is not null)
        {
            var line = context.ProductionLines.Find(lineId)
                ?? throw new InvalidOperationException("Производственная линия не найдена.");
            efficiency = Math.Clamp(line.EfficiencyFactor, 0.5f, 2.0f);
        }

        return quantity * product.ProductionTimePerUnit / efficiency;
    }

    public async Task<(bool Ok, string Message)> ValidateMaterialsAsync(int productId, int quantity)
    {
        var requirements = await context.ProductMaterials
            .Include(pm => pm.Material)
            .Where(pm => pm.ProductId == productId)
            .ToListAsync();

        if (requirements.Count == 0)
        {
            return (true, string.Empty);
        }

        foreach (var req in requirements)
        {
            var needed = req.QuantityNeeded * quantity;
            if (req.Material.Quantity < needed)
            {
                return (false,
                    $"Недостаточно материала «{req.Material.Name}»: нужно {needed} {req.Material.UnitOfMeasure}, на складе {req.Material.Quantity}.");
            }
        }

        return (true, string.Empty);
    }

    public async Task ReserveMaterialsAsync(int productId, int quantity)
    {
        var requirements = await context.ProductMaterials
            .Include(pm => pm.Material)
            .Where(pm => pm.ProductId == productId)
            .ToListAsync();

        foreach (var req in requirements)
        {
            req.Material.Quantity -= req.QuantityNeeded * quantity;
        }

        await context.SaveChangesAsync();
    }

    public DateTime CalculateEstimatedEnd(DateTime start, int productId, int quantity, int? lineId)
    {
        var minutes = CalculateProductionMinutes(productId, quantity, lineId);
        return start.AddMinutes(minutes);
    }
}
