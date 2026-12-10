namespace TravelAgency.Entities;

public class Hotel
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int CityId { get; set; }
    public City City { get; set; } = null!;
    public byte Stars { get; set; }
    public decimal PricePerDay { get; set; }
    public bool IsFoodIncluded { get; set; }
    public string? ExtraOptions { get; set; }
}