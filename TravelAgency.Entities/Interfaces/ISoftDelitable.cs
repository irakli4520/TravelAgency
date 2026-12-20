namespace TravelAgency.Entities.Interfaces;

public interface ISoftDeletable : IUpdatable
{
    bool IsActive { get; set; }
}