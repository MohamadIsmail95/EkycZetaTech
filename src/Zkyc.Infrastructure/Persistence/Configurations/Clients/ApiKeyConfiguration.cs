using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zkyc.Domain.Kyc.Clients;

namespace Zkyc.Infrastructure.Persistence.Configurations.Clients
{
    public class ApiKeyConfiguration : IEntityTypeConfiguration<ApiKey>
    {
        public void Configure(EntityTypeBuilder<ApiKey> builder)
        {
            builder.ToTable("ApiKeys");
            builder.HasKey(a => a.Id);
            builder.Property(a => a.KeyHash).IsRequired().HasMaxLength(512);
            builder.Property(a => a.ApplicationId).IsRequired();
            builder.Property(a => a.CreatedAt).IsRequired();

            //builder.HasOne(a => a.Application)
            //       .WithMany(app => app.ApiKeys)
            //       .HasForeignKey(a => a.ApplicationId)
            //       .OnDelete(DeleteBehavior.Cascade);
        }
    }
}