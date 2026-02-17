using System;
using System.Collections.Generic;
using System.Text;
using Zkyc.Domain.Common;

namespace Zkyc.Domain.Kyc.Users
{
    public class RefreshToken : Entity<RefreshToken>
    {
        public string Token { get; set; } = default!;
        public string UserId { get; set; } = default!;
        public DateTime ExpiryDate { get; set; }
        public bool IsRevoked { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? RevokedAt { get; set; }

        public virtual KycUser User { get; set; } = default!;
    }
}
