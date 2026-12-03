using System.Data;
using TravelAgency.Repositories.Interfaces;

namespace TravelAgency.Repositories;

public class UnitOfWorkFactory
{
    public static IUnitOfWork Create(TravelAgencyDbContext context) 
        => new UnitOfWork(context);
}