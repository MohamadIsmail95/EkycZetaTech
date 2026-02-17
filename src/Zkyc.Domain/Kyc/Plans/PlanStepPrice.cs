using System.ComponentModel.DataAnnotations.Schema;
using Zkyc.Domain.Common;
using Zkyc.Domain.Kyc.Workflows;

namespace Zkyc.Domain.Kyc.Plans
{
    public class PlanStepPrice: Entity<PlanStepPrice>
    {
        [ForeignKey("Plan")]
        public string PlanId {get;set;}= string.Empty;
        [ForeignKey("Step")]
        public string StepId {get;set;}= string.Empty;
        public int UsageUpTo {get;set;}= 0;
        public decimal Price {get;set;}= 0;
        public DateTimeOffset StartsAt {get;set;} = DateTimeOffset.UtcNow;
        public DateTimeOffset? ExpiresAt {get;set;} = null;
        public Plan? Plan {get;set;}
        public Step? Step {get;set;}
    }
}