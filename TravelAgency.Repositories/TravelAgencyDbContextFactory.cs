using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using TravelAgency.Configuration;


namespace TravelAgency.Repositories;

public class TravelAgencyDbContextFactory
    : IDesignTimeDbContextFactory<TravelAgencyDbContext>
{
    public TravelAgencyDbContext CreateDbContext(string[] args)
    {
        var connectionString = ConfigurationManager.Configuration["ConnectionStrings:TravelAgency"]!;

        var options = new DbContextOptionsBuilder<TravelAgencyDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new TravelAgencyDbContext(options);
    }
}