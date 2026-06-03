using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Notification.Entities
{
    class NewSaleNotification
    {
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

        public NewSaleNotification(Model.Sale s )
        {
            this.Customer = string.Format("{0} | {1}", s.Customer.Code, s.Customer.Name);
            this.SaleOrder = string.Format("{0}{1}",s.Company.CompanyStartFolio.PrefixSale,s.Folio);
            this.Observation = s.Observations ?? "";
            this.DateRequired = string.Format("{0:yyyy-MM-dd}", s.CommitmentDate);
            this.Company = s.Company.LegalName;

        }
        public NewSaleNotification() { }

    }

}
