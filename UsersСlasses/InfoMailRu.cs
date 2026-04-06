using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nel5.UsersСlasses
{
    
        public class InfoMailRu : InfoEmail
        {
            public InfoMailRu(StringPair emailAdressTo, string subject, string body)
            : base(emailAdressTo, subject, body)
            {
                SmtpClientAdress = "smtp.mail.ru";
                EmailAdressFrom = new StringPair(" ndn06@mail.ru", "Нелюбова Дарья Николаевна");
                EmailPassword = "03G1vkHNTOhaGR8Q662x";
                Port = -1;
            }
        }
}
