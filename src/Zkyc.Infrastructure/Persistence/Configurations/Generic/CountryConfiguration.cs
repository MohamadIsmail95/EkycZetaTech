using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zkyc.Domain.Kyc.Generic;

namespace Zkyc.Infrastructure.Persistence.Configurations.Generic
{
    public class CountryConfiguration : IEntityTypeConfiguration<Country>
    {
        public void Configure(EntityTypeBuilder<Country> builder)
        {
            builder.ToTable("Countries");
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Code)
                .IsRequired()
                .HasMaxLength(3)
                .IsFixedLength();

            builder.Property(c => c.PhoneExtension)
                .HasMaxLength(5);

            builder.Property(c => c.Icon)
                .HasMaxLength(500);

            // Relationship with Continent - Restrict (already configured in ContinentConfiguration)
            //builder.HasOne(c => c.Continent)
            //    .WithMany(co => co.Countries)
            //    .HasForeignKey(c => c.ContinentId)
            //    .OnDelete(DeleteBehavior.Restrict);

            // Relationship with Documents - Restrict to prevent deletion of countries with associated documents
            //builder.HasMany(c => c.Documents)
            //    .WithOne(d => d.IssueCountry)
            //    .HasForeignKey(d => d.IssueCountryId)
            //    .OnDelete(DeleteBehavior.Restrict);

            // Relationship with Clients - Restrict to prevent deletion of countries with active clients
            //builder.HasMany(c => c.Clients)
            //    .WithOne(cl => cl.Country)
            //    .HasForeignKey(cl => cl.CountryId)
            //    .OnDelete(DeleteBehavior.Restrict);

            // Indexes for performance
            builder.HasIndex(c => c.Code).IsUnique();
            builder.HasIndex(c => c.ContinentId);
        }
    }
}
