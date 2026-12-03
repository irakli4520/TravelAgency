namespace TravelAgency.Entities;

public class City
{
    public int Id { get; set; }
    public string CityName { get; set; } = null!;
    public Country Country { get; set; } = null!;
    public ICollection<Hotel>? Hotels { get; set; }
    public ICollection<Tour>? Tours { get; set; }
    public ICollection<TourCity> TourCities { get; set; } = null!;
}