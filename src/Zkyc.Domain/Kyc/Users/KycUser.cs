using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;
using Zkyc.Domain.Kyc.Clients;
namespace Zkyc.Domain.Kyc.Users
{

    public class KycUser : IdentityUser<string>
    {
        [ForeignKey("Client")]
        public string? ClientId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
        public bool IsActive { get; set; } = true;
        public virtual Client? Client { get; set; }
        public virtual ICollection<Application> Applications { get; set; } = new List<Application>();
        public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    }
}