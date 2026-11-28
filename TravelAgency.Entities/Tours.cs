namespace TravelAgency.Entities;

public class Tours
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    public decimal TotalPrice { get; set; }
    public ICollection<CityTours> CityTours { get; set; } = null!;
}