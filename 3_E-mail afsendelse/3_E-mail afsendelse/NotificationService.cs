using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace _3_E_mail_afsendelse
{
    public class NotificationService
    {
        // both provided from the outside (dependency injection), so you can choose which implementations to use
        private readonly IEmailSender _emailSender;
        private readonly ILogger<NotificationService> _logger; //  it can log information, warnings, or errors

        public NotificationService(IEmailSender emailSender, ILogger<NotificationService> logger)
        {
            _emailSender = emailSender;
            _logger = logger;
        }

        public void SendTestEmail()
        {
            _logger.LogInformation("Sending test email...");
            _emailSender.SendEmail("test@example.com", "Test Subject", "This is a test email.");
            _logger.LogInformation("Test email sent.");
        }
    }
}
