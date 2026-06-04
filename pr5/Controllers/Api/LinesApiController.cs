using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionSystem.Data;
using ProductionSystem.Models;

namespace ProductionSystem.Controllers.Api;

[ApiController]
[Route("api/lines")]
public class LinesApiController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductionLine>>> GetAll([FromQuery] bool available = false)
    {
        var query = context.ProductionLines
            .Include(l => l.CurrentWorkOrder)
            .ThenInclude(w => w!.Product)
            .AsQueryable();

        if (available)
        {
            query = query.Where(l => l.Status == "Active" && l.CurrentWorkOrderId == null);
        }

        return Ok(await query.OrderBy(l => l.Name).ToListAsync());
    }

    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] LineStatusDto dto)
    {
        var line = await context.ProductionLines.FindAsync(id);
        if (line is null)
        {
            return NotFound();
        }

        if (dto.Status is not ("Active" or "Stopped"))
        {
            return BadRequest("Статус должен быть Active или Stopped.");
        }

        line.Status = dto.Status;
        await context.SaveChangesAsync();
        return Ok(line);
    }

    [HttpGet("{id:int}/schedule")]
    public async Task<ActionResult> GetSchedule(int id)
    {
        var line = await context.ProductionLines.FindAsync(id);
        if (line is null)
        {
            return NotFound();
        }

        var orders = await context.WorkOrders
            .Where(w => w.ProductionLineId == id && w.Status != "Cancelled" && w.Status != "Completed")
            .Include(w => w.Product)
            .OrderBy(w => w.StartDate)
            .Select(w => new
            {
                w.Id,
                Product = w.Product.Name,
                w.Quantity,
                w.StartDate,
                w.EstimatedEndDate,
                w.Status,
                w.ProgressPercent
            })
            .ToListAsync();

        return Ok(new { lineId = id, line.Name, orders });
    }
}
