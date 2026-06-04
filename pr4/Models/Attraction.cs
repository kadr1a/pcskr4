namespace TouristGuide.Models;

public class Attraction
{
    public int Id { get; set; }
    public int CityId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
    public string History { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string WorkingHours { get; set; } = string.Empty;
    public decimal? VisitCost { get; set; }

    public City City { get; set; } = null!;
}
