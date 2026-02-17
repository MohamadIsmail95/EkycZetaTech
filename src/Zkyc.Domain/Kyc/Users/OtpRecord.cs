using System;
using System.Collections.Generic;
using System.Text;
using Zkyc.Domain.Common;
using Zkyc.Domain.Kyc.Plans;

namespace Zkyc.Domain.Kyc.Users
{
    public class OtpRecord : Entity<OtpRecord>
    {
        public string PhoneOrEmail { get; set; } = default!;
        public string EmailVerificationToken { get; set; } = string.Empty;
        public string Code { get; set; } = default!;
        public DateTime Expiry { get; set; }
        public bool IsUsed { get; set; } = false;
        public int ResendCount { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


        public OtpRecord() { }

        public OtpRecord(string phoneOrEmail, string code, string emailVerificationToken)
        {
            PhoneOrEmail = phoneOrEmail;
            Code = code;
            Expiry = DateTime.UtcNow.AddMinutes(60);
            EmailVerificationToken = emailVerificationToken;
        }

    }
}
