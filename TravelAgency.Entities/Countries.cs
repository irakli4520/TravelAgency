namespace TravelAgency.Entities;

public class Countries
{
    public int Id { get; set; }
    public string Country { get; set; } = null!;
    public ICollection<Cities>? Cities { get; set; }
}