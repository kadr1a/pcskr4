namespace ProductionSystem.Models;

public class ProductMaterial
{
    public int ProductId { get; set; }
    public int MaterialId { get; set; }
    public decimal QuantityNeeded { get; set; }

    public Product Product { get; set; } = null!;
    public Material Material { get; set; } = null!;
}
