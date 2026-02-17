using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Zkyc.Domain.Kyc.Workflows;

namespace Zkyc.Domain.Kyc.Subscriptions
{
    public class StepUsage
    {
        [Key]
        [ForeignKey("BillingPeriod")]
        public string BillingPeriodId { get; set; } = string.Empty;
        [Key]
        [ForeignKey("Step")]
        public string StepId { get; set; } = string.Empty;
        public int UsageCount { get; set; } = 0;
        public virtual BillingPeriod? BillingPeriod { get; set; }
        public virtual Step? Step { get; set; }
    }
}