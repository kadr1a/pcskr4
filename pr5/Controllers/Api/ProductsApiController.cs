using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionSystem.Data;
using ProductionSystem.Models;

namespace ProductionSystem.Controllers.Api;

[ApiController]
[Route("api/products")]
public class ProductsApiController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetAll([FromQuery] string? category)
    {
        var query = context.Products.AsQueryable();
        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(p => p.Category == category);
        }

        return Ok(await query.OrderBy(p => p.Name).ToListAsync());
    }

    [HttpGet("{id:int}/materials")]
    public async Task<ActionResult> GetMaterials(int id)
    {
        var exists = await context.Products.AnyAsync(p => p.Id == id);
        if (!exists)
        {
            return NotFound();
        }

        var materials = await context.ProductMaterials
            .Where(pm => pm.ProductId == id)
            .Include(pm => pm.Material)
            .Select(pm => new
            {
                pm.MaterialId,
                pm.Material.Name,
                pm.QuantityNeeded,
                pm.Material.UnitOfMeasure,
                pm.Material.Quantity
            })
            .ToListAsync();

        return Ok(materials);
    }

    [HttpPost]
    public async Task<ActionResult<Product>> Create([FromBody] ProductCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            return BadRequest("Наименование продукта обязательно.");
        }

        var product = new Product
        {
            Name = dto.Name.Trim(),
            Category = dto.Category,
            ProductionTimePerUnit = dto.ProdTime,
            Description = string.Empty,
            Specifications = "{}"
        };

        context.Products.Add(product);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { id = product.Id }, product);
    }
}
