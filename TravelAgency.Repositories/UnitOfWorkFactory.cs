using Microsoft.EntityFrameworkCore;
using TravelAgency.Repositories.Interfaces;

namespace TravelAgency.Repositories;

public static class UnitOfWorkFactory
{
    public static IUnitOfWork Create(string connection)
    {
        ArgumentNullException.ThrowIfNull(connection);
        
        var options = new DbContextOptionsBuilder<TravelAgencyDbContext>()
            .UseSqlServer(connection)
            .Options;
        
        return new UnitOfWork(new TravelAgencyDbContext(options));
    }
}