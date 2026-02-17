using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zkyc.Domain.Kyc.Generic;

namespace Zkyc.Infrastructure.Persistence.Configurations.Generic
{
    public class ContinentConfiguration : IEntityTypeConfiguration<Continent>
    {
        public void Configure(EntityTypeBuilder<Continent> builder)
        {
            builder.ToTable("Continents");
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Code)
                .IsRequired()
                .HasMaxLength(10);

            // Relationship with Countries - Restrict to prevent accidental deletion of reference data
            //builder.HasMany(c => c.Countries)
            //    .WithOne(co => co.Continent)
            //    .HasForeignKey(co => co.ContinentId)
            //    .OnDelete(DeleteBehavior.Restrict);

            // Index for lookups
            builder.HasIndex(c => c.Code).IsUnique();
        }
    }
}
