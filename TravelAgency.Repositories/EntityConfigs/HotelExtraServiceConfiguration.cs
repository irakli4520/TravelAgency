using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TravelAgency.Entities;

namespace TravelAgency.Repositories.EntityConfigs;

public class HotelExtraServiceConfiguration : IEntityTypeConfiguration<HotelExtraService>
{
    public void Configure(EntityTypeBuilder<HotelExtraService> builder)
    {
        builder.HasKey(hes => new {hes.HotelId, hes.ExtraServiceId});
        
        builder.HasOne(hes => hes.Hotel).WithMany(h => h.HotelExtraServices);
        
        builder.HasOne(hes => hes.ExtraService).WithMany(es => es.HotelExtraServices);
    }
}