namespace TravelAgency.Entities;

public class TouristTour
{
    public int TouristId { get; set; }
    public Tourist Tourist { get; set; } = null!;
    public int TourId { get; set; }
    public Tour Tour { get; set; } = null!;
    public DateTime BookingDate { get; set; }
    public DateTime StartTour { get; set; }
    public DateTime EndTour { get; set; }
}