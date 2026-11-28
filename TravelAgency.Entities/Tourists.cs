namespace TravelAgency.Entities;

public class Tourists
{
    public int Id { get; set; }
    public string PersonalId { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public DateTime BirthDate { get; set; }
    public string PhoneNumber { get; set; } = null!;
    public ICollection<Tours>? ToursVisited { get; set; }
}