using System.ComponentModel.DataAnnotations.Schema;
using Zkyc.Domain.Common;
using Zkyc.Domain.Kyc.Users;
using Zkyc.Domain.Kyc.Workflows;

namespace Zkyc.Domain.Kyc.Clients
{
    public enum ApplicationStatus
    {
        Active,
        Inactive,
        Suspended
    }
    public class Application : Entity<Application>
    {
        public string Name { get; set; } = "Default Application";
        public string Description { get; set; } = string.Empty;
        public bool IsSandbox { get; set; } = false;
        public ApplicationStatus Status { get; set; } = ApplicationStatus.Active;
        [ForeignKey("Client")]
        public string ClientId { get; set; } = string.Empty;
        public virtual Client? Client { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
        public virtual ICollection<ApiKey> ApiKeys { get; set; } = new List<ApiKey>();
        public virtual ICollection<Webhook> Webhooks { get; set; } = new List<Webhook>();
        public virtual ICollection<KycUser> Users { get; set; } = new List<KycUser>();
        public virtual ICollection<Workflow> Workflows { get; set; } = new List<Workflow>();
    }
}