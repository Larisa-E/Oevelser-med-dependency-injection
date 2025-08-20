using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3_E_mail_afsendelse
{
    public interface IEmailSender
    {
        void SendEmail(string to, string subject, string body);
    }
}
