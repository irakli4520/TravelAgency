using TravelAgency.Entities.Interfaces;

namespace TravelAgency.Entities;

public class Tour : ISoftDeletable
{
    public int TourId { get; set; }
    public string TourName { get; set; } = null!;
    public string TourCode { get; set; } = null!;
    public decimal TotalPrice { get; set; }
    public int MaxParticipants { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public ICollection<TourCity> TourCities { get; set; } = null!;
    public ICollection<TouristTour> TouristTours { get; set; } = null!;
    public DateTime? UpdateDate { get; set; }
    public bool IsActive { get; set; }
}