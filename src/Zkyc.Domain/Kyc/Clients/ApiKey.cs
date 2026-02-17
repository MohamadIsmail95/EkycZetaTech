using System.ComponentModel.DataAnnotations.Schema;
using Zkyc.Domain.Common;

namespace Zkyc.Domain.Kyc.Clients
{
    public class ApiKey : Entity<ApiKey>
    {
        [ForeignKey("Application")]
        public string ApplicationId { get; set; } = string.Empty;
        public Application? Application { get; set; }
        public string KeyPrefix { get; set; } = string.Empty;
        public string KeyHash { get; set; } = string.Empty;
        public string PlainKey { get; set; } = string.Empty;
        public string KeyEnvId { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset ExpiresAt { get; set; } = DateTimeOffset.MaxValue;

    }
}