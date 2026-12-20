using TravelAgency.Entities.Interfaces;

namespace TravelAgency.Entities;

public class Tourist : ISoftDeletable
{
    public int Id { get; set; }
    public string PersonalId { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public DateTime BirthDate { get; set; }
    public string PhoneNumber { get; set; } = null!;
    public ICollection<TouristTour> TouristTours { get; set; } = null!;
    public DateTime? UpdateDate { get; set; }
    public bool IsActive { get; set; }
}