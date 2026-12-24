using TravelAgency.Entities.Interfaces;

namespace TravelAgency.Entities;

public class Tourist : ISoftDeletable
{
    public int TouristId { get; set; }
    public string TouristName { get; set; } = null!;
    public string TouristLastName { get; set; } = null!;
    public string PersonalNumber { get; set; } = null!;
    public DateTime DateOfBirth { get; set; }
    public string PhoneNumber { get; set; } = null!;
    public ICollection<TouristTour> TouristTours { get; set; } = null!;
    public DateTime? UpdateDate { get; set; }
    public bool IsActive { get; set; }
}