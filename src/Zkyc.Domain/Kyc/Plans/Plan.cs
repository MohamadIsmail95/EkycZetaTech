using System.ComponentModel.DataAnnotations;
using Zkyc.Domain.Common;

namespace Zkyc.Domain.Kyc.Plans
{
    public class Plan: Entity<Plan>
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        [Required]
        public string Code {get;set;} = string.Empty;
        [Required]
        public decimal MinimumMonthlyCommitment {get;set;} = 0;
        [Required]
        public decimal VerificationPrice {get;set;} = 0;
        public ICollection<PlanFeature> Features {get;set;} = new List<PlanFeature>();
        public DateTimeOffset CreatedAt {get;set;} = DateTimeOffset.UtcNow;
        public DateTimeOffset? UpdatedAt {get;set;} = DateTimeOffset.UtcNow;
    }
}