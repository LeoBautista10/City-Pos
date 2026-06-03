using ITNS.ERP.Model;
using System;
using System.Linq;
using System.Collections.Generic;

namespace ITNS.ERP.Services.Notification.Entities
{
    class AppointmentConfirmationNotification
    {
        [NotificationEmailField("User")]
        public string User { get; set; }
        [NotificationEmailField("NumberFolio")]
        public string NumberFolio { get; set; }
        [NotificationEmailField("Technical")]
        public string Technical { get; set; }
        public AppointmentConfirmationNotification(Appoiment_Folios af,string User, string Technical) 
        {
            this.User = User;
            this.NumberFolio = string.Format("{0}{1}", af.Folios.Company.CompanyStartFolio.PrefixHelpDeskAppoiment, af.Appoiment?.Folio);
            this.Technical = Technical;
        }
        public AppointmentConfirmationNotification() { }

    }
}
