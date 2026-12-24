using TravelAgency.Entities.Interfaces;

namespace TravelAgency.Entities;

public class City : ISoftDeletable
{
    public int CityId { get; set; }
    public string CityName { get; set; } = null!;
    public int CountryId { get; set; }
    public Country Country { get; set; } = null!;
    public ICollection<TourCity> TourCities { get; set; } = null!;
    public DateTime? UpdateDate { get; set; }
    public bool IsActive { get; set; }
}