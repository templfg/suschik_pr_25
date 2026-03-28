using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Mail;

namespace suschik_pr_25.Classes
{
    internal class SendingEmail
    {
        private InfoEmailSending InfoEmailSending { get; set; }

        public SendingEmail( InfoEmailSending infoEmailSending)
        {
            InfoEmailSending = infoEmailSending ?? throw new ArgumentNullException(nameof(infoEmailSending));
        }

        public void Send()
        {
            try
            {
                SmtpClient smtpClient = new SmtpClient(InfoEmailSending.SmtpClientAdress);

                smtpClient.UseDefaultCredentials = true;
                smtpClient.EnableSsl = true;

                NetworkCredential basicAuthentificationInfo =
                    new NetworkCredential(
                        InfoEmailSending.EmailAdressSender.EmailAdress,
                        InfoEmailSending.EmailPassword);

                smtpClient.Credentials = basicAuthentificationInfo;

                MailAddress sender = new MailAddress(
                    InfoEmailSending.EmailAdressSender.EmailAdress,
                    InfoEmailSending.EmailAdressSender.Name);

                MailAddress receiver = new MailAddress(
                    InfoEmailSending.EmailAdressReceiver.EmailAdress,
                    InfoEmailSending.EmailAdressReceiver.Name);

                MailMessage message = new MailMessage(sender, receiver);

                MailAddress replyTo = new MailAddress(InfoEmailSending.EmailAdressSender.EmailAdress);

                message.ReplyToList.Add(replyTo);

                message.Subject = InfoEmailSending.Subject;
                message.SubjectEncoding = Encoding.UTF8;

                message.Body = InfoEmailSending.Body;
                message.BodyEncoding = Encoding.UTF8;

                smtpClient.Send(message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
