using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Zkyc.Client.Contracts.V1.DTOs.Account
{
    public class RefreshTokenResponse
    {
        public string AccessToken { get; set; } = default!;
        public string RefreshToken { get; set; } = default!;
        public string TokenType { get; set; } = "Bearer";
        public DateTime ExpiresIn { get; set; }
    }
}
