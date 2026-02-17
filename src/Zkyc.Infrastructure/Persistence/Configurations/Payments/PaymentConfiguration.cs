using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zkyc.Domain.Kyc.Payments;

namespace Zkyc.Infrastructure.Persistence.Configurations.Payments
{
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.ToTable("Payments");
            builder.HasKey(p => p.Id);

            builder.Property(p => p.GateWay)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(p => p.GateWayTransactionId)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(p => p.Amount)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(p => p.Currency)
                .IsRequired()
                .HasMaxLength(3);

            builder.Property(p => p.CapturedAt)
                .IsRequired();

            // Relationship with Wallet - Restrict to break the cascade cycle
            // This prevents deleting a Wallet that has Payment records
            //builder.HasOne(p => p.Wallet)
            //    .WithMany()
            //    .HasForeignKey(p => p.WalletId)
            //    .OnDelete(DeleteBehavior.Restrict);

            // Relationship with WalletTransaction - Restrict to preserve audit trail
            // WalletTransactionId can be empty initially (before payment is captured)
            //builder.HasOne(p => p.WalletTransaction)
            //    .WithMany()
            //    .HasForeignKey(p => p.WalletTransactionId)
            //    .OnDelete(DeleteBehavior.Restrict)
            //    .IsRequired(false);

            // Indexes for better query performance
            builder.HasIndex(p => p.WalletId);
            builder.HasIndex(p => p.GateWayTransactionId);
            builder.HasIndex(p => p.Status);
        }
    }
}
