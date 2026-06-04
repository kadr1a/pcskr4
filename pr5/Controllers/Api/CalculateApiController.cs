using Microsoft.AspNetCore.Mvc;
using ProductionSystem.Services;

namespace ProductionSystem.Controllers.Api;

[ApiController]
[Route("api/calculate")]
public class CalculateApiController(ProductionService production) : ControllerBase
{
    [HttpPost("production")]
    public ActionResult CalculateProduction([FromBody] Models.ProductionCalculateDto dto)
    {
        try
        {
            var minutes = production.CalculateProductionMinutes(dto.ProductId, dto.Quantity);
            return Ok(new
            {
                productId = dto.ProductId,
                quantity = dto.Quantity,
                productionMinutes = minutes,
                estimatedEnd = DateTime.Now.AddMinutes(minutes)
            });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }
}
