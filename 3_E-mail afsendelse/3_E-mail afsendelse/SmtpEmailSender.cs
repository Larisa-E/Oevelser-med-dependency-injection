using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3_E_mail_afsendelse
{
    // send real emails using the SMTP protocol
    public class SmtpEmailSender : IEmailSender
    {
        public void SendEmail(string to, string subject, string body)
        {
            Console.WriteLine($"[SMTP] Sending email to {to} with subject '{subject}': {body}");
        }
    }
}
