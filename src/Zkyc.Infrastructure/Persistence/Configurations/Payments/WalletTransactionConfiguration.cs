using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zkyc.Domain.Kyc.Payments;

namespace Zkyc.Infrastructure.Persistence.Configurations.Payments
{
    public class WalletTransactionConfiguration : IEntityTypeConfiguration<WalletTransaction>
    {
        public void Configure(EntityTypeBuilder<WalletTransaction> builder)
        {
            builder.ToTable("WalletTransactions");
            builder.HasKey(wt => wt.Id);

            builder.Property(wt => wt.Amount)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(wt => wt.BalanceBefore)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(wt => wt.BalanceAfter)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(wt => wt.Currency)
                .IsRequired()
                .HasMaxLength(3);

            builder.Property(wt => wt.Description)
                .HasMaxLength(500);

            builder.Property(wt => wt.ReferenceId)
                .HasMaxLength(100);

            builder.Property(wt => wt.IdempotencyKey)
                .HasMaxLength(100);

            builder.Property(wt => wt.CreatedAt)
                .IsRequired();

            // Relationship with Wallet - Restrict delete to preserve transaction history
            //builder.HasOne(wt => wt.Wallet)
            //    .WithMany()
            //    .HasForeignKey(wt => wt.WalletId)
            //    .OnDelete(DeleteBehavior.Restrict);

            // Index for better query performance
            builder.HasIndex(wt => wt.WalletId);
            builder.HasIndex(wt => wt.IdempotencyKey);
            builder.HasIndex(wt => new { wt.ReferenceType, wt.ReferenceId });
        }
    }
}
