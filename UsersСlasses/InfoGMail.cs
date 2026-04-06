using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nel5.UsersСlasses
{
        public class InfoGmail : InfoEmail
        {
            public InfoGmail(StringPair emailAdressTo, string subject, string body)
            : base(emailAdressTo, subject, body)
            {
                SmtpClientAdress = "smtp.gmail.com";
                EmailAdressFrom = new StringPair("dashanelubova1@gmail.com", "Нелюбова Дарья Николаевна");
                EmailPassword = "vgnv kwvo ylee svdw";
                Port = 587;
            }
        }
}
