using Microsoft.EntityFrameworkCore;
using TravelAgency.Configuration;
using TravelAgency.Entities;

namespace TravelAgency.Repositories;

public class TravelAgencyDbContext : DbContext
{
    public DbSet<City> Cities { get; set; } = null!;
    public DbSet<Country> Countries { get; set; } = null!;
    public DbSet<Hotel> Hotels { get; set; } = null!;
    public DbSet<Tourist> Tourists { get; set; } = null!;
    public DbSet<Tour> Tours { get; set; } = null!;
    public DbSet<TourCity> TourCities { get; set; } = null!;
    public DbSet<TouristTour> TouristTours { get; set; } = null!;
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.UseSqlServer(ConfigurationManager.Configuration["ConnectionStrings:TravelAgency"]);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {  
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TravelAgencyDbContext).Assembly);
    }
}