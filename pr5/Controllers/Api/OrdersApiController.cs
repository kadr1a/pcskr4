using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionSystem.Data;
using ProductionSystem.Models;
using ProductionSystem.Services;

namespace ProductionSystem.Controllers.Api;

[ApiController]
[Route("api/orders")]
public class OrdersApiController(AppDbContext context, ProductionService production) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult> GetAll([FromQuery] string? status, [FromQuery] string? date)
    {
        var query = context.WorkOrders
            .Include(w => w.Product)
            .Include(w => w.ProductionLine)
            .AsQueryable();

        if (status?.Equals("active", StringComparison.OrdinalIgnoreCase) == true)
        {
            query = query.Where(w => w.Status == "Pending" || w.Status == "InProgress");
        }

        if (date?.Equals("today", StringComparison.OrdinalIgnoreCase) == true)
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);
            query = query.Where(w => w.StartDate >= today && w.StartDate < tomorrow);
        }

        var orders = await query.OrderByDescending(w => w.Id).ToListAsync();
        return Ok(orders);
    }

    [HttpPost]
    public async Task<ActionResult> Create([FromBody] OrderCreateDto dto)
    {
        var product = await context.Products.FindAsync(dto.ProductId);
        if (product is null)
        {
            return NotFound("Продукт не найден.");
        }

        if (dto.Quantity <= 0)
        {
            return BadRequest("Количество должно быть больше нуля.");
        }

        var (ok, message) = await production.ValidateMaterialsAsync(dto.ProductId, dto.Quantity);
        if (!ok)
        {
            return BadRequest(message);
        }

        ProductionLine? line = null;
        if (dto.LineId is not null)
        {
            line = await context.ProductionLines.FindAsync(dto.LineId);
            if (line is null)
            {
                return NotFound("Производственная линия не найдена.");
            }

            if (line.Status != "Active" || line.CurrentWorkOrderId is not null)
            {
                return BadRequest("Линия недоступна для нового заказа.");
            }
        }

        var start = DateTime.Now;
        var order = new WorkOrder
        {
            ProductId = dto.ProductId,
            ProductionLineId = dto.LineId,
            Quantity = dto.Quantity,
            StartDate = start,
            EstimatedEndDate = production.CalculateEstimatedEnd(start, dto.ProductId, dto.Quantity, dto.LineId),
            Status = "Pending",
            ProgressPercent = 0
        };

        context.WorkOrders.Add(order);
        await context.SaveChangesAsync();
        await production.ReserveMaterialsAsync(dto.ProductId, dto.Quantity);

        if (line is not null)
        {
            line.CurrentWorkOrderId = order.Id;
            await context.SaveChangesAsync();
        }

        await context.Entry(order).Reference(w => w.Product).LoadAsync();
        if (order.ProductionLineId is not null)
        {
            await context.Entry(order).Reference(w => w.ProductionLine).LoadAsync();
        }

        return CreatedAtAction(nameof(GetDetails), new { id = order.Id }, order);
    }

    [HttpPut("{id:int}/progress")]
    public async Task<IActionResult> UpdateProgress(int id, [FromBody] OrderProgressDto dto)
    {
        var order = await context.WorkOrders
            .Include(w => w.ProductionLine)
            .FirstOrDefaultAsync(w => w.Id == id);

        if (order is null)
        {
            return NotFound();
        }

        order.ProgressPercent = Math.Clamp(dto.Percent, 0, 100);
        if (order.ProgressPercent > 0 && order.Status == "Pending")
        {
            order.Status = "InProgress";
        }

        if (order.ProgressPercent >= 100)
        {
            order.Status = "Completed";
            order.ProgressPercent = 100;
            if (order.ProductionLine is not null)
            {
                order.ProductionLine.CurrentWorkOrderId = null;
            }
        }

        await context.SaveChangesAsync();
        return Ok(order);
    }

    [HttpGet("{id:int}/details")]
    public async Task<ActionResult> GetDetails(int id)
    {
        var order = await context.WorkOrders
            .Include(w => w.Product)
            .ThenInclude(p => p.ProductMaterials)
            .ThenInclude(pm => pm.Material)
            .Include(w => w.ProductionLine)
            .FirstOrDefaultAsync(w => w.Id == id);

        if (order is null)
        {
            return NotFound();
        }

        var productionMinutes = production.CalculateProductionMinutes(
            order.ProductId, order.Quantity, order.ProductionLineId);

        return Ok(new
        {
            order,
            productionMinutes,
            materials = order.Product.ProductMaterials.Select(pm => new
            {
                pm.Material.Name,
                Required = pm.QuantityNeeded * order.Quantity,
                pm.Material.UnitOfMeasure
            })
        });
    }
}
