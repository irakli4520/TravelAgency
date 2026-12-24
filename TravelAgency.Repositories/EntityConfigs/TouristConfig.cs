using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TravelAgency.Entities;

namespace TravelAgency.Repositories.EntityConfigs;

public class TouristConfig : IEntityTypeConfiguration<Tourist>
{
    public void Configure(EntityTypeBuilder<Tourist> builder)
    {
        builder.Property(t => t.TouristName).HasMaxLength(100);

        builder.Property(t => t.TouristLastName).HasMaxLength(100);
        
        builder.Property(t => t.PersonalNumber).HasMaxLength(11).IsFixedLength();

        builder.Property(t => t.PhoneNumber).HasMaxLength(20);

        builder.HasIndex(t => t.PhoneNumber).IsUnique();
    }
}