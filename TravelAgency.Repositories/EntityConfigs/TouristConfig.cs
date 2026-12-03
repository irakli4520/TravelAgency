using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TravelAgency.Entities;

namespace TravelAgency.Repositories.EntityConfigs;

public class TouristConfig : IEntityTypeConfiguration<Tourist>
{
    public void Configure(EntityTypeBuilder<Tourist> builder)
    {
        builder.Property(t => t.FirstName).HasMaxLength(100);

        builder.Property(t => t.LastName).HasMaxLength(100);
        
        builder.Property(t => t.PersonalId).HasMaxLength(11).IsFixedLength();

        builder.Property(t => t.PhoneNumber).HasMaxLength(20);

        builder.HasIndex(t => t.PhoneNumber).IsUnique();
    }
}