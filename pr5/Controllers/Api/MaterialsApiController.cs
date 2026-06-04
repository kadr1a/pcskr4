using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionSystem.Data;
using ProductionSystem.Models;

namespace ProductionSystem.Controllers.Api;

[ApiController]
[Route("api/materials")]
public class MaterialsApiController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Material>>> GetAll([FromQuery(Name = "low_stock")] bool lowStock = false)
    {
        var query = context.Materials.AsQueryable();
        if (lowStock)
        {
            query = query.Where(m => m.Quantity <= m.MinimalStock);
        }

        return Ok(await query.OrderBy(m => m.Name).ToListAsync());
    }

    [HttpPost]
    public async Task<ActionResult<Material>> Create([FromBody] MaterialCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            return BadRequest("Название материала обязательно.");
        }

        var material = new Material
        {
            Name = dto.Name.Trim(),
            Quantity = dto.Quantity,
            UnitOfMeasure = dto.Unit,
            MinimalStock = dto.MinStock
        };

        context.Materials.Add(material);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { id = material.Id }, material);
    }

    [HttpPut("{id:int}/stock")]
    public async Task<IActionResult> UpdateStock(int id, [FromBody] StockUpdateDto dto)
    {
        var material = await context.Materials.FindAsync(id);
        if (material is null)
        {
            return NotFound();
        }

        material.Quantity = dto.Amount;
        await context.SaveChangesAsync();
        return Ok(material);
    }
}
