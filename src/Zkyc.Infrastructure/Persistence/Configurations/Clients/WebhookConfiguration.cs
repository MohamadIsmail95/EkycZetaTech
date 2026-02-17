using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zkyc.Domain.Kyc.Clients;

namespace Zkyc.Infrastructure.Persistence.Configurations.Clients
{
    public class WebhookConfiguration : IEntityTypeConfiguration<Webhook>
    {
        public void Configure(EntityTypeBuilder<Webhook> builder)
        {
            builder.ToTable("Webhooks");
            builder.HasKey(w => w.Id);
            builder.Property(w => w.Url).IsRequired().HasMaxLength(2048);
            builder.Property(w => w.Purpose).IsRequired();
            builder.Property(w => w.CreatedAt).IsRequired();

            //builder.HasOne(w => w.Application)
            //       .WithMany(a => a.Webhooks)
            //       .HasForeignKey(w => w.ApplicationId)
            //       .OnDelete(DeleteBehavior.Cascade);
        }
    }
}