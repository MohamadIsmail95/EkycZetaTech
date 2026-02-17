using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Zkyc.Domain.Common;

namespace Zkyc.Domain.Kyc.Payments
{
    public enum PaymentStatus
    {
        Initiated, Authorized, Captured, Failed, Refunded
    }
    public class Payment : Entity<Payment>
    {
        [ForeignKey("Wallet")]
        public string WalletId { get; set; } = string.Empty;
        [Required]
        public string GateWay { get; set; } = string.Empty;
        [Required]
        public string GateWayTransactionId { get; set; } = string.Empty;
        public decimal Amount { get; set; } = 0;
        [Required]
        public string Currency { get; set; } = "USD";
        public PaymentStatus Status { get; set; } = PaymentStatus.Initiated;
        public DateTimeOffset CapturedAt { get; set; } = DateTimeOffset.UtcNow;
        public Wallet? Wallet { get; set; }

        public string WalletTransactionId { get; set; } = string.Empty;
        public WalletTransaction? WalletTransaction { get; set; }
    }
}