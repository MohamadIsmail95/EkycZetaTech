using System;
using System.Collections.Generic;
using System.Text;

namespace Zkyc.Client.Contracts.V1.DTOs.Account
{
    public class ResendOtpResponse
    {
        public string Message { get; set; } = string.Empty;
        public string EmailSentTo { get; set; } = string.Empty;
        public int ExpiresInMinutes { get; set; }
        public int CooldownSeconds { get; set; } //Must wait before resending


        public ResendOtpResponse() { }

        public ResendOtpResponse(string message, string emailSentTo, int expiresInMinutes, int cooldownSeconds)
        {
            Message = message;
            EmailSentTo = emailSentTo;
            ExpiresInMinutes = expiresInMinutes;
            CooldownSeconds = cooldownSeconds;
        }

    }
}
