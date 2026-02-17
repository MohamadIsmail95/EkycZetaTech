using System.ComponentModel.DataAnnotations.Schema;
using Zkyc.Domain.Common;
using Zkyc.Domain.Kyc.Workflows;

namespace Zkyc.Domain.Kyc.Subscriptions
{
    public class SubscriptionStepPrice : Entity<SubscriptionStepPrice>
    {
        [ForeignKey("Subscription")]
        public string SubscriptionId { get; set; } = string.Empty;
        [ForeignKey("Step")]
        public string StepId { get; set; } = string.Empty;
        public int UsageUpTo { get; set; } = 0;
        public decimal Price { get; set; } = 0;
        public DateTimeOffset StartsAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? ExpiresAt { get; set; } = null;
        public virtual Subscription? Subscription { get; set; }
        public virtual Step? Step { get; set; }
    }
}