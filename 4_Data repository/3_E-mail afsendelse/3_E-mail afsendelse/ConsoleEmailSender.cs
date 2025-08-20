using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3_E_mail_afsendelse
{
    // just writes the email details (to, subject, body)
    public class ConsoleEmailSender : IEmailSender
    {
        public void SendEmail(string to, string subject, string body)
        {
            Console.WriteLine($"[Console] To: {to}\nSubject: {subject}\nBody: {body}");
        }
    }
}
