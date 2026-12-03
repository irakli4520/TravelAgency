namespace TravelAgency.Entities;

public class TourCity
{
    public int Duration { get; set; }
    public int CityId { get; set; }
    public City City { get; set; } = null!;
    
    public int TourId { get; set; }
    public Tour Tour { get; set; } = null!;
}