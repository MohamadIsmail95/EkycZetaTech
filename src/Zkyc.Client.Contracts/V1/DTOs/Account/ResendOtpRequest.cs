using System;
using System.Collections.Generic;
using System.Text;

namespace Zkyc.Client.Contracts.V1.DTOs.Account
{
    public class ResendOtpRequest
    {
        public string Email { get; set; } = string.Empty;
    }
}
