using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zkyc.Domain.Kyc.Generic;

namespace Zkyc.Infrastructure.Persistence.Configurations.Generic
{
    public class DocumentTypeConfiguration : IEntityTypeConfiguration<DocumentType>
    {
        public void Configure(EntityTypeBuilder<DocumentType> builder)
        {
            builder.ToTable("DocumentTypes");
            builder.HasKey(dt => dt.Id);

            builder.Property(dt => dt.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(dt => dt.Code)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(dt => dt.DefaultRequireBothSides)
                .IsRequired()
                .HasDefaultValue(true);

            // Relationship with Documents - Restrict to preserve reference data integrity
            //builder.HasMany<Document>()
            //    .WithOne(d => d.DocumentType)
            //    .HasForeignKey(d => d.DocumentTypeId)
            //    .OnDelete(DeleteBehavior.Restrict);

            // Index for lookups
            builder.HasIndex(dt => dt.Code).IsUnique();
        }
    }
}
