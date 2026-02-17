using System;
using System.Collections.Generic;
using System.Text;

namespace Zkyc.Notifications.EmailService.Interfaces
{
    public interface IEmailSender
    {
        Task SendEmailAsync(string to, string subject, string body);

    }
}
