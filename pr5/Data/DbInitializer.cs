using ProductionSystem.Models;

namespace ProductionSystem.Data;

public static class DbInitializer
{
    public static void Seed(AppDbContext context)
    {
        if (context.Products.Any())
        {
            return;
        }

        var steel = new Material { Name = "Сталь", Quantity = 500, UnitOfMeasure = "кг", MinimalStock = 100 };
        var plastic = new Material { Name = "Пластик ABS", Quantity = 200, UnitOfMeasure = "кг", MinimalStock = 50 };
        var bolts = new Material { Name = "Болты M6", Quantity = 50, UnitOfMeasure = "шт", MinimalStock = 200 };
        var paint = new Material { Name = "Краска", Quantity = 30, UnitOfMeasure = "литр", MinimalStock = 10 };

        context.Materials.AddRange(steel, plastic, bolts, paint);
        context.SaveChanges();

        var widget = new Product
        {
            Name = "Корпус устройства A1",
            Description = "Пластиковый корпус для электронного модуля",
            Specifications = """{"material":"ABS","color":"black"}""",
            Category = "Корпуса",
            MinimalStock = 20,
            ProductionTimePerUnit = 15
        };
        var frame = new Product
        {
            Name = "Металлическая рама B2",
            Description = "Несущая рама из стали",
            Specifications = """{"steel_grade":"S235","weight_kg":2.5}""",
            Category = "Каркасы",
            MinimalStock = 10,
            ProductionTimePerUnit = 45
        };

        context.Products.AddRange(widget, frame);
        context.SaveChanges();

        context.ProductMaterials.AddRange(
            new ProductMaterial { ProductId = widget.Id, MaterialId = plastic.Id, QuantityNeeded = 0.5m },
            new ProductMaterial { ProductId = widget.Id, MaterialId = bolts.Id, QuantityNeeded = 4 },
            new ProductMaterial { ProductId = frame.Id, MaterialId = steel.Id, QuantityNeeded = 3 },
            new ProductMaterial { ProductId = frame.Id, MaterialId = paint.Id, QuantityNeeded = 0.2m }
        );

        context.ProductionLines.AddRange(
            new ProductionLine { Name = "Линия №1", Status = "Active", EfficiencyFactor = 1.0f },
            new ProductionLine { Name = "Линия №2", Status = "Stopped", EfficiencyFactor = 1.2f },
            new ProductionLine { Name = "Линия №3", Status = "Active", EfficiencyFactor = 0.8f }
        );

        context.SaveChanges();
    }
}
