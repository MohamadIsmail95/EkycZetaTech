using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zkyc.Domain.Kyc.Clients;

namespace Zkyc.Infrastructure.Persistence.Configurations.Clients
{
    public class ClientConfiguration : IEntityTypeConfiguration<Client>
    {
        public void Configure(EntityTypeBuilder<Client> builder)
        {
            builder.ToTable("Clients");
            builder.HasKey(c => c.Id);
            builder.Property(c => c.OrganizationName).IsRequired().HasMaxLength(255);
            builder.Property(c => c.CreatedAt).IsRequired();

            // Relationship with Country - Restrict to prevent deletion of countries with active clients
            //builder.HasOne(c => c.Country)
            //    .WithMany(co => co.Clients)
            //    .HasForeignKey(c => c.CountryId)
            //    .OnDelete(DeleteBehavior.Restrict);
        }
    }
}