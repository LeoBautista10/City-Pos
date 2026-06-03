using ITNS.ERP.Model;
using System;
using System.Linq;
using System.Collections.Generic;

namespace ITNS.ERP.Services.Notification.Entities
{
    class FolioAdminNotification
    {
        [NotificationEmailField("User")]
        public string User { get; set; }
        [NotificationEmailField("NumberFolio")]
        public string Folio { get; set; }
        public FolioAdminNotification(Folios f, string User)
        {
            this.User = User;
            this.Folio = string.Format("{0}{1}", f.Company.CompanyStartFolio.PrefixHelpDesk, f.Folio);
        }
        public FolioAdminNotification() { }
    }
}