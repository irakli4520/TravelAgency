namespace TravelAgency.Entities;

public class Tour
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public decimal TotalPrice { get; set; }
    public ICollection<TourCity> TourCities { get; set; } = null!;
    public ICollection<TouristTour> TouristTours { get; set; } = null!;
}