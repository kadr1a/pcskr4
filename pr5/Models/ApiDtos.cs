using System.Text.Json.Serialization;

namespace ProductionSystem.Models;

public class MaterialCreateDto
{
    public string Name { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;

    [JsonPropertyName("min_stock")]
    public decimal MinStock { get; set; }
}

public class StockUpdateDto
{
    public decimal Amount { get; set; }
}

public class ProductCreateDto
{
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("prod_time")]
    public int ProdTime { get; set; }

    public string Category { get; set; } = string.Empty;
}

public class LineStatusDto
{
    public string Status { get; set; } = string.Empty;
}

public class OrderCreateDto
{
    [JsonPropertyName("product_id")]
    public int ProductId { get; set; }

    public int Quantity { get; set; }

    [JsonPropertyName("line_id")]
    public int? LineId { get; set; }
}

public class OrderProgressDto
{
    public int Percent { get; set; }
}

public class ProductionCalculateDto
{
    [JsonPropertyName("product_id")]
    public int ProductId { get; set; }

    public int Quantity { get; set; }
}
