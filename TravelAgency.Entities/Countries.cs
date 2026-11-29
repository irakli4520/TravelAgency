namespace TravelAgency.Entities;

public class Country
{
    public int Id { get; set; }
    public string CountryName { get; set; } = null!;
    public ICollection<City>? Cities { get; set; }
}