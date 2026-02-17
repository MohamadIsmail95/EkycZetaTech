using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zkyc.Domain.Kyc.Clients;


namespace Zkyc.Infrastructure.Persistence.Configurations.Clients
{
    public class ApplicationConfiguration : IEntityTypeConfiguration<Application>
    {
        public void Configure(EntityTypeBuilder<Application> builder)
        {
            builder.ToTable("Applications");
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Name).IsRequired().HasMaxLength(255);
            builder.Property(a => a.Description).HasMaxLength(1024);
            builder.Property(a => a.CreatedAt).IsRequired();
            //builder.HasOne(a => a.Client)
            //       .WithMany(c => c.Applications)
            //       .HasForeignKey(a => a.ClientId)
            //       .OnDelete(DeleteBehavior.Cascade);
        }
    }
}