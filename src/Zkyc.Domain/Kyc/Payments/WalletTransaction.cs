using System.ComponentModel.DataAnnotations.Schema;
using Zkyc.Domain.Common;

namespace Zkyc.Domain.Kyc.Payments
{
    public enum WalletTransactionType
    {
        Credit,
        Debit
    }
    public enum TransactionReferenceType
    {
        Payment,
        Invoice,
        StepExecution,
        AddOn,
        ManualAdjustment,
        Other
    }
    public enum WalletTransactionStatus
    {
        Pending = 0,
        Completed = 1,
        Failed = 2,
        Cancelled = 3,
        Reversed = 4,
        Adjusted = 5,
        Expired = 6,
        Disputed = 7
    }
    public class WalletTransaction : Entity<WalletTransaction>
    {
        [ForeignKey("Wallet")]
        public string WalletId { get; set; } = string.Empty;
        public virtual Wallet? Wallet { get; set; }
        public WalletTransactionType TransactionType { get; set; } = WalletTransactionType.Credit;
        public decimal Amount { get; set; } = 0;
        public string Currency { get; set; } = "USD";
        public string Description { get; set; } = string.Empty;
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? OccuredAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? DueAt { get; set; } = DateTimeOffset.MaxValue;
        public decimal BalanceBefore { get; set; } = 0;
        public decimal BalanceAfter { get; set; } = 0;
        public TransactionReferenceType ReferenceType { get; set; } = TransactionReferenceType.Other;
        public string ReferenceId { get; set; } = string.Empty;
        public string IdempotencyKey { get; set; } = string.Empty;
        public WalletTransactionStatus Status { get; set; } = WalletTransactionStatus.Pending;
    }
}