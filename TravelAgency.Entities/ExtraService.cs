using TravelAgency.Entities.Interfaces;

namespace TravelAgency.Entities;

public class ExtraService : ISoftDeletable
{
    
    public int Id { get; set; }
    public string ServiceName { get; set; } = null!;
    public string? Description { get; set; }
    public ICollection<HotelExtraService> HotelExtraServices { get; set; } = null!;
    public DateTime? UpdateDate { get; set; }
    public bool IsActive { get; set; }
}