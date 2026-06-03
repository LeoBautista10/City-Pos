using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Notification.Entities
{
   public class Token2AF
    {
        [NotificationEmailField("User")]
        public string Name { get; set; }

        [NotificationEmailField("Token")]
        public string Token { get; set; }
        [NotificationEmailField("url")]
        public string UrlAzul { get; set; }

        public Token2AF(string UserName, string Token, string Url = "")
        {
            this.Name = UserName;
            this.Token = Token;
            this.UrlAzul = Url;

        }
        public Token2AF() { }
    }
}
