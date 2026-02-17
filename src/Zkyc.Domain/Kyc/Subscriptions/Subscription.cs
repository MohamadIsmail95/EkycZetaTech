using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Zkyc.Domain.Common;
using Zkyc.Domain.Kyc.Clients;
using Zkyc.Domain.Kyc.Payments;
using Zkyc.Domain.Kyc.Plans;

namespace Zkyc.Domain.Kyc.Subscriptions
{
    public class Subscription : Entity<Subscription>
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public decimal MinimumMothlyCommitment { get; set; } = 0;
        public decimal VerificationPrice { get; set; } = 0;
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset StartsAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset ExpiresAt { get; set; } = DateTimeOffset.MaxValue;
        [ForeignKey("Plan")]
        public string PlanId { get; set; } = string.Empty;
        public Plan? Plan { get; set; }
        [ForeignKey("Client")]
        public string ClientId { get; set; } = string.Empty;
        public virtual Client? Client { get; set; }
        public bool IsActive => ExpiresAt > DateTimeOffset.UtcNow;
        public virtual ICollection<BillingPeriod> BillingPeriods { get; set; } = new List<BillingPeriod>();
        public virtual ICollection<SubscriptionFeature> SubscriptionFeatures { get; set; } = new List<SubscriptionFeature>();
        public virtual ICollection<SubscriptionStepPrice> SubscriptionStepPrices { get; set; } = new List<SubscriptionStepPrice>();
    }
}