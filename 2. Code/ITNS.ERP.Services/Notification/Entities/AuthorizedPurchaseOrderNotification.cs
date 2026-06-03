using ITNS.ERP.Model;
using System.Collections.Generic;

namespace ITNS.ERP.Services.Notification.Entities
{
    class AuthorizedPurchaseOrderNotification
    {
        [NotificationEmailField("User")]
        public string User { get; set; }
        [NotificationEmailField("PurchaseOrder")]
        public string Folio { get; set; }
        [NotificationEmailField("Provider")]
        public string Provider { get; set; }
        [NotificationEmailField("DateRequired")]
        public string DateRequired { get; set; }
        [NotificationEmailField("Observations")]
        public string Observations { get; set; }
        [NotificationEmailField("Company")]
        public string Company { get; set; }

        public AuthorizedPurchaseOrderNotification(PurchaseOrder po)
        {

            this.Folio = (po.PO_External ? string.Format("{0}{1}", po.Company.CompanyStartFolio.PrefixPurchaseOrder, po.PurchaseOrderExternal.Folio) : string.Format("{0}{1}", po.Company.CompanyStartFolio.PrefixPurchaseOrder, po.Folio));
            this.Provider = string.Format("{0} | {1}", po.Provider.Code, po.Provider.Name);
            this.DateRequired = string.Format("{0:yyyy-MM-dd}", po.RequiredDate);
            this.Observations = (string.IsNullOrEmpty(po.Quotation.Observations) ? " " : po.Quotation.Observations);
            this.Company = po.Company.LegalName;
        }

        public AuthorizedPurchaseOrderNotification() { }
    }
}
