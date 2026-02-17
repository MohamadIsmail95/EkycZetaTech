using System;
using System.Collections.Generic;
using System.Text;

namespace Zkyc.Client.Contracts.V1.DTOs.Account
{
    public class RefreshTokenRequest
    {
        public string RefreshToken { get; set; } = default!;
    }
}
