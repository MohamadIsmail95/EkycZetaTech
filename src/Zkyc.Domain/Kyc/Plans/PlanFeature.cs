using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Zkyc.Domain.Common;

namespace Zkyc.Domain.Kyc.Plans
{
    public class PlanFeature: Entity<PlanFeature>
    {
        [Required]
        public string Name {get;set;} = string.Empty;
        public string Description {get;set;} = string.Empty;
        [Required]
        public string Key {get;set;} = string.Empty;
        [Required]
        public string Value {get;set;} = string.Empty;
        [ForeignKey("Plan")]
        public string PlanId {get;set;} = string.Empty;
        public Plan? Plan {get;set;}
        public DateTimeOffset CreatedAt {get;set;} = DateTimeOffset.UtcNow;
        public DateTimeOffset? UpdatedAt {get;set;} = DateTimeOffset.UtcNow;
    }
}