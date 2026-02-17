using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Zkyc.Domain.Common;

namespace Zkyc.Domain.Kyc.Clients
{
    public enum WebhookPurpose
    {
        SessionUpdate,
        Notification,
        DataSync
    }
    public class Webhook : Entity<Webhook>
    {
        [Required]
        public string Url { get; set; } = string.Empty;
        public WebhookPurpose Purpose { get; set; } = WebhookPurpose.SessionUpdate;
        public bool IsActive { get; set; } = true;
        [Required]
        public string SecretKey { get; set; } = string.Empty;
        public string SecretEnvId { get; set; } = string.Empty;
        [ForeignKey("Application")]
        public string ApplicationId { get; set; } = string.Empty;
        public Application? Application { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? ExpiresAt { get; set; } = DateTimeOffset.MaxValue;
    }
}