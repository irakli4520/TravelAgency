namespace TravelAgency.Entities;

public class Cities
{
    public int Id { get; set; }
    public string City { get; set; } = null!;
    public Countries Country { get; set; } = null!;
    public ICollection<Hotels>? Hotels { get; set; }
    public ICollection<Tours>? Tours { get; set; }
    public ICollection<CityTours> CityTours { get; set; } = null!;
}