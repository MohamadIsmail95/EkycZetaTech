using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zkyc.Domain.Kyc.Generic;

namespace Zkyc.Infrastructure.Persistence.Configurations.Generic
{
    public class DocumentConfiguration : IEntityTypeConfiguration<Document>
    {
        public void Configure(EntityTypeBuilder<Document> builder)
        {
            builder.ToTable("Documents");
            builder.HasKey(d => d.Id);

            builder.Property(d => d.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(d => d.Code)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(d => d.RequireBothSides)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(d => d.TemplateObjectKey)
                .HasMaxLength(500);

            builder.Property(d => d.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            // Relationship with Country - Restrict to break cascade cycle
            // This prevents deleting a Country that has Document records
            //builder.HasOne(d => d.IssueCountry)
            //    .WithMany(c => c.Documents)
            //    .HasForeignKey(d => d.IssueCountryId)
            //    .OnDelete(DeleteBehavior.Restrict);

            // Relationship with DocumentType - Restrict to preserve reference data
            //builder.HasOne(d => d.DocumentType)
            //    .WithMany()
            //    .HasForeignKey(d => d.DocumentTypeId)
            //    .OnDelete(DeleteBehavior.Restrict);

            // Many-to-many relationship with Workflows (will be configured in WorkflowConfiguration or via convention)
            //builder.HasMany(d => d.Workflows)
            //    .WithMany(w => w.AcceptedDocuments);

            // Indexes for performance
            builder.HasIndex(d => d.Code).IsUnique();
            builder.HasIndex(d => d.IssueCountryId);
            builder.HasIndex(d => d.DocumentTypeId);
            builder.HasIndex(d => d.IsActive);
        }
    }
}
