using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ITNS.ERP.Services.Notification.Entities
{
    class AuthorizedPickingListNotification
    {
        [NotificationEmailField("Status")]
        public string Status { get; set; }
        [NotificationEmailField("FPickingList")]
        public string FPickingList { get; set; }
        [NotificationEmailField("Customer")]
        public string Customer { get; set; }
        [NotificationEmailField("User")]
        public string User { get; set; }
        [NotificationEmailField("SaleOrder")]
        public string SaleOrder { get; set; }
        [NotificationEmailField("Observation")]
        public string Observation { get; set; }
        [NotificationEmailField("DateRequired")]
        public string DateRequired { get; set; }
        [NotificationEmailField("Company")]
        public string Company { get; set; }

        public AuthorizedPickingListNotification(Model.PickingList p, string Status)
        {
            this.Status = Status;
            this.Customer = string.Format("{0} | {1}", p.Sale.Customer.Code, p.Sale.Customer.Name);
            this.FPickingList = string.Format("{0} |{1}", p.Sale.Company.CompanyStartFolio.PrefixPickingList, p.Folio);
            this.SaleOrder = string.Format("{0}{1}", p.Sale.Company.CompanyStartFolio.PrefixSale, p.Sale.Folio);
            this.Observation = p.Observations ?? "";
            this.DateRequired = string.Format("{0:yyyy-MM-dd}", p.Sale.CommitmentDate);
            this.Company = p.Sale.Company.LegalName;
        }

      
    }
}
