using TravelAgency.Entities.Interfaces;

namespace TravelAgency.Entities;

public class Hotel : ISoftDeletable
{
    public int HotelId { get; set; }
    public string HotelName { get; set; } = null!;
    public byte Rating { get; set; }
    public decimal PricePerDay { get; set; }
    public bool IncludesFood { get; set; }
    public string? ExtraServices { get; set; } 
    public int CityId { get; set; }
    public City City { get; set; } = null!;
    public DateTime? UpdateDate { get; set; }
    public bool IsActive { get; set; }
    public ICollection<HotelExtraService> HotelExtraServices { get; set; } = null!;
}