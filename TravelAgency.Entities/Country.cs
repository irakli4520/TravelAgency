using TravelAgency.Entities.Interfaces;

namespace TravelAgency.Entities;

public class Country : ISoftDeletable
{
    public int CountryId { get; set; }
    public string CountryName { get; set; } = null!;
    public ICollection<City>? Cities { get; set; }
    public DateTime? UpdateDate { get; set; }
    public bool IsActive { get; set; }
}