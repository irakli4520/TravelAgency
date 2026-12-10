using TravelAgency.Repositories.Interfaces;

namespace TravelAgency.Repositories;

public static class UnitOfWorkFactory
{
    public static IUnitOfWork Create(TravelAgencyDbContext context) 
        => new UnitOfWork(context);
}