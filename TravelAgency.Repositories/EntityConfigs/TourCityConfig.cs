using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TravelAgency.Entities;

namespace TravelAgency.Repositories.EntityConfigs;

public class TourCityConfig : IEntityTypeConfiguration<TourCity>
{
    public void Configure(EntityTypeBuilder<TourCity> builder)
    {
        builder.HasKey(ct => new {ct.CityId, ct.TourId});

        builder.HasOne(ct => ct.City).WithMany(c => c.TourCities);

        builder.HasOne(ct => ct.Tour).WithMany(t => t.TourCities);
        
        builder.HasOne(ct => ct.Hotel).WithMany(h => h.TourCities).OnDelete(DeleteBehavior.Restrict);
    }
}