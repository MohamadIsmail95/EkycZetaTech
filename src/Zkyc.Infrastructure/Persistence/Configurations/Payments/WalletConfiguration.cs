using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zkyc.Domain.Kyc.Payments;

namespace Zkyc.Infrastructure.Persistence.Configurations.Payments
{
    public class WalletConfiguration : IEntityTypeConfiguration<Wallet>
    {
        public void Configure(EntityTypeBuilder<Wallet> builder)
        {
            builder.ToTable("Wallets");
            builder.HasKey(w => w.Id);

            builder.Property(w => w.AvailableBalance)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(w => w.ReservedBalance)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(w => w.Currency)
                .IsRequired()
                .HasMaxLength(3);

            builder.Property(w => w.CreatedAt)
                .IsRequired();

            // Relationship with Client - Restrict delete to prevent orphaning financial data

            //builder.HasOne(w => w.Client)
            //    .WithMany()
            //    .HasForeignKey(w => w.ClientId)
            //    .OnDelete(DeleteBehavior.Restrict);

            // RowVersion for optimistic concurrency control
            builder.Property(w => w.RowVersion)
                .IsConcurrencyToken();
        }
    }
}
