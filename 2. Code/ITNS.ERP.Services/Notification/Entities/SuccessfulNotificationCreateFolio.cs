using ITNS.ERP.Model;
using System;
using System.Linq;
using System.Collections.Generic;
namespace ITNS.ERP.Services.Notification.Entities
{
    class SuccessfulNotificationCreateFolio
    {
        [NotificationEmailField("User")]
        public string User { get; set; }
        [NotificationEmailField("Phone")]
        public string Phone { get; set; }

        [NotificationEmailField("Comment")]
        public string Comment { get; set; }

        [NotificationEmailField("NumberFolio")]
        public string NumberFolio { get; set; }

        [NotificationEmailField("RequestUser")]
        public string RequestUser { get; set; }
        public SuccessfulNotificationCreateFolio() { }
        public SuccessfulNotificationCreateFolio(Folios f)
        {
            this.User = f.Full_Name;
            this.Phone = f.Phone;
           
            this.Comment =f.ResponsibleDepartment != Model.System.enums.ResponsibleDepartment.Alcoholimetros? f.Comment: "Alcoholímetros";
            this.NumberFolio= string.Format("{0}{1}", f.Company.CompanyStartFolio.PrefixHelpDesk, f.Folio);

            this.RequestUser = f.User.FullName;
        }
    }
}
