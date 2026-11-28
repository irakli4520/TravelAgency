using Microsoft.EntityFrameworkCore;
using TravelAgency.Configuration;
using TravelAgency.Entities;

namespace TravelAgency.Repositories;

public class TravelAgencyDbContext : DbContext
{
    public DbSet<Cities> Cities { get; set; } = null!;
    public DbSet<Countries> Countries { get; set; } = null!;
    public DbSet<Hotels> Hotels { get; set; } = null!;
    public DbSet<Tourists> Tourists { get; set; } = null!;
    public DbSet<Tours> Tours { get; set; } = null!;
    public DbSet<CityTours> CityTours { get; set; } = null!;
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.UseSqlServer(ConfigurationManager.Configuration["ConnectionStrings:TravelAgency"]);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<CityTours>().HasKey(ct => new {ct.CityId, ct.TourId});

        modelBuilder.Entity<CityTours>()
            .HasOne(ct => ct.City)
            .WithMany(c => c.CityTours);

        modelBuilder.Entity<CityTours>()
            .HasOne(ct => ct.Tour)
            .WithMany(t => t.CityTours);
        
        modelBuilder.Entity<Cities>()
            .Property(c => c.City)
            .HasMaxLength(100);
        
        modelBuilder.Entity<Countries>()
            .Property(c => c.Country)
            .HasMaxLength(100);
        
        modelBuilder.Entity<Hotels>()
            .Property(h => h.Name)
            .HasMaxLength(100);

        modelBuilder.Entity<Hotels>()
            .Property(h => h.PricePerDay)
            .HasColumnType("money");
        
        modelBuilder.Entity<Tourists>()
            .Property(t => t.FirstName)
            .HasMaxLength(100);

        modelBuilder.Entity<Tourists>()
            .Property(t => t.LastName)
            .HasMaxLength(100);
        
        modelBuilder.Entity<Tourists>()
            .Property(t => t.PersonalId)
            .HasMaxLength(11)
            .IsFixedLength();

        modelBuilder.Entity<Tourists>()
            .Property(t => t.PhoneNumber)
            .HasMaxLength(20);

        modelBuilder.Entity<Tourists>()
            .HasIndex(t => t.PhoneNumber)
            .IsUnique();
        
        modelBuilder.Entity<Tours>()
            .Property(t => t.Name)
            .HasMaxLength(100);

        modelBuilder.Entity<Tours>()
            .Property(t => t.TotalPrice)
            .HasColumnType("money");
    }
}