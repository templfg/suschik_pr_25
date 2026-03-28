using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace suschik_pr_25.Classes
{
    internal class InfoEmailSending
    {
        public InfoEmailSending( string smtpAdress,
                                 StringPair adressSender,
                                 string emailPassword,
                                 StringPair adressReceiver,
                                 string subject,
                                 string body)
        {
            SmtpClientAdress = String.IsNullOrEmpty(smtpAdress) ?
                throw new Exception("Нельзя вставлять пробелы и пустые значения!") :
                smtpAdress;

            EmailAdressSender = adressSender ?? throw new ArgumentNullException(nameof(adressSender));

            EmailPassword = String.IsNullOrEmpty(emailPassword) ?
                throw new Exception("Нельзя вставлять пробелы и пустые значения!") :
                emailPassword;

            EmailAdressReceiver = adressReceiver ?? throw new ArgumentNullException(nameof(adressReceiver));

            Subject = subject ?? throw new ArgumentNullException(nameof(subject));

            Body = body ?? throw new ArgumentNullException(nameof(body));
        }

        public string SmtpClientAdress { get; set; }
        public StringPair EmailAdressSender { get; set; }
        public string EmailPassword { get; set; }
        public StringPair EmailAdressReceiver { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
    }
}
