using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using suschik_pr_25.Classes;

namespace suschik_pr_25
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            Emailtb.Text = "task_code_development@list.ru";
            Nametb.Text = "Антон Игоревич";
        }

        private void buttonSend_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace( Emailtb.Text ) ||
                String.IsNullOrEmpty(Nametb.Text) ||
                String.IsNullOrEmpty(Subjecttb.Text) || 
                String.IsNullOrEmpty(Bodytb.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            string smtp = "smtp.mail.ru";
            StringPair emailSender = new StringPair("jst_allow@internet.ru", "Сущик Артём");
            string password = "lKk9NxS4VJmwz3Y2x0QK";

            StringPair emailReceiver = new StringPair(Emailtb.Text, Nametb.Text);
            string subject = Subjecttb.Text;
            string body = $"{DateTime.Now} \n" +
                $"{Dns.GetHostName()} \n" +
                $"{Dns.GetHostAddresses(Dns.GetHostName()).First()} \n" +
                $"{Bodytb.Text}";

            InfoEmailSending info = new InfoEmailSending(smtp, emailSender, password, emailReceiver, subject, body);

            SendingEmail sendingEmail = new SendingEmail(info);
            sendingEmail.Send();

            MessageBox.Show("Письмо отправлено!");
            foreach (TextBox textBox in Controls.OfType<TextBox>()) textBox.Text = "";
        }
    }
}
