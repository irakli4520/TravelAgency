namespace TravelAgency.Entities;

public class CityTours
{
    public int Duration { get; set; }
    public int CityId { get; set; }
    public Cities City { get; set; } = null!;
    
    public int TourId { get; set; }
    public Tours Tour { get; set; } = null!;
}