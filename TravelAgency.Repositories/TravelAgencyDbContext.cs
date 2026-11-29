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
    public DbSet<CityTour> CityTours { get; set; } = null!;
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.UseSqlServer(ConfigurationManager.Configuration["ConnectionStrings:TravelAgency"]);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {  
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<CityTour>().HasKey(ct => new {ct.CityId, ct.TourId});

        modelBuilder.Entity<CityTour>()
            .HasOne(ct => ct.City)
            .WithMany(c => c.CityTours);

        modelBuilder.Entity<CityTour>()
            .HasOne(ct => ct.Tour)
            .WithMany(t => t.CityTours);
        
        modelBuilder.Entity<City>()
            .Property(c => c.CityName)
            .HasMaxLength(100);
        
        modelBuilder.Entity<Country>()
            .Property(c => c.CountryName)
            .HasMaxLength(100);
        
        modelBuilder.Entity<Hotel>()
            .Property(h => h.Name)
            .HasMaxLength(100);

        modelBuilder.Entity<Hotel>()
            .Property(h => h.PricePerDay)
            .HasColumnType("money");
        
        modelBuilder.Entity<Tourist>()
            .Property(t => t.FirstName)
            .HasMaxLength(100);

        modelBuilder.Entity<Tourist>()
            .Property(t => t.LastName)
            .HasMaxLength(100);
        
        modelBuilder.Entity<Tourist>()
            .Property(t => t.PersonalId)
            .HasMaxLength(11)
            .IsFixedLength();

        modelBuilder.Entity<Tourist>()
            .Property(t => t.PhoneNumber)
            .HasMaxLength(20);

        modelBuilder.Entity<Tourist>()
            .HasIndex(t => t.PhoneNumber)
            .IsUnique();
        
        modelBuilder.Entity<Tour>()
            .Property(t => t.Name)
            .HasMaxLength(100);

        modelBuilder.Entity<Tour>()
            .Property(t => t.TotalPrice)
            .HasColumnType("money");
    }
}