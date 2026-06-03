using ITNS.ERP.Model;
using System;

namespace ITNS.ERP.Services.Notification.Entities
{
    class EditedPurchaseOrderNotification
    {
        [NotificationEmailField("User")]
        public string User { get; set; }      
        [NotificationEmailField("Folio")]
        public string Folio { get; set; }
        [NotificationEmailField("Date")]
        public string ModifiedDate { get; set; }
        [NotificationEmailField("User_Modified")]
        public string UserModified { get; set; }
       
        [NotificationEmailField("Company")]
        public string Company{ get; set; }


        public EditedPurchaseOrderNotification(PurchaseOrder po, CompanyAuthorizationRange car,string Company)
        {
            //usuario que autorizara
            switch (po.Sys_PurchaseStatusId_FK)
            {
                case 21:
                    this.User = car.User1.FullName;
                    break;
                case 22:
                    this.User = car.User2.FullName;
                    break;
                case 23:
                    this.User = car.User3.FullName;
                    break;
            }

            this.Folio = string.Format("{0}", po.Folio);

            if (po.Modified_Date == null || po.Modified_Date.HasValue)
                this.ModifiedDate = string.Format("{0:yyyy-MM-dd}", DateTime.Now);
            else
                this.ModifiedDate = string.Format("{0:yyyy-MM-dd}", po.Modified_Date);

            this.UserModified = po.User.FullName; //usuario que modifica la oc
            this.Company = Company;
        }

        public EditedPurchaseOrderNotification() { }
    }
}
