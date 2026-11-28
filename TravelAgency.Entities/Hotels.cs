namespace TravelAgency.Entities;

public class Hotels
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public Cities City { get; set; } = null!;
    public byte Stars { get; set; }
    public decimal PricePerDay { get; set; }
    public bool IsFoodIncluded { get; set; }
    public string? ExtraOptions { get; set; }
}