using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Zkyc.Domain.Common;
using Zkyc.Domain.Kyc.Clients;

namespace Zkyc.Domain.Kyc.Payments
{
    public class Wallet : Entity<Wallet>
    {
        [ForeignKey("Client")]
        public string ClientId { get; set; } = string.Empty;
        public decimal AvailableBalance { get; set; } = 0;
        public decimal ReservedBalance { get; set; } = 0;
        [Required]
        public string Currency { get; set; } = "USD";
        public string RowVersion { get; set; } = string.Empty;
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
        public virtual Client? Client { get; set; }
        public virtual ICollection<WalletTransaction> Transactions { get; set; } = new List<WalletTransaction>();
    }
}