using System.ComponentModel.DataAnnotations.Schema;
using Zkyc.Domain.Common;

namespace Zkyc.Domain.Kyc.Subscriptions
{
    public class BillingPeriod : Entity<BillingPeriod>
    {
        [ForeignKey("Subscription")]
        public string SubscriptionId { get; set; } = string.Empty;
        public DateTimeOffset StartsAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset ExpiresAt { get; set; } = DateTimeOffset.MaxValue;
        public decimal AmountBilled { get; set; } = 0;
        public virtual Subscription? Subscription { get; set; }
        public bool IsCurrent => StartsAt <= DateTimeOffset.UtcNow && ExpiresAt > DateTimeOffset.UtcNow;
        public virtual ICollection<StepUsage> StepUsages { get; set; } = new List<StepUsage>();
    }
}