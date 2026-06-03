using ITNS.ERP.Model;
using System;
using System.Linq;
using System.Collections.Generic;

namespace ITNS.ERP.Services.Notification.Entities
{
    class TechnicalNotification
    {
        [NotificationEmailField("User")]
        public string User { get; set; }
        [NotificationEmailField("NumberFolio")]
        public string Folio { get; set; }
        [NotificationEmailField("Id")]
        public string Id { get; set; }

        public TechnicalNotification(Folios f, string name)
        {


            this.Folio = string.Format("{0}{1}", f.Company.CompanyStartFolio.PrefixHelpDesk, f.Folio);

            this.User = name;
            this.Id = f.Id.ToString();

        }
        public TechnicalNotification() { }
    }
}
