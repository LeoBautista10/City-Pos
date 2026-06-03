using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Notification.Entities
{
    class InvoiceNotification
    {
        [NotificationEmailField("User")]
        public string User { get; set; }

        [NotificationEmailField("Provider")]
        public string Provider { get; set; }

        [NotificationEmailField("PurchaseOrder")]
        public string PurchaseOrder { get; set; }

        [NotificationEmailField("Invoice")]
        public string Invoice { get; set; }

        [NotificationEmailField("InvoiceDate")]
        public string InvoiceDate { get; set; }

        [NotificationEmailField("InvoiceTotal")]
        public string InvoiceTotal { get; set; }

        [NotificationEmailField("Comment")]
        public string Comment { get; set; }

        [NotificationEmailField("Email")]
        public string Email { get; set; }
       
        [NotificationEmailField("Company")]
        public string Company { get; set; }

        public InvoiceNotification(PPInvoice C, PurchaseOrder PO)
        {
            User = "";
            Provider =string.Format("{0} {1}", C.ProviderName,C.ProviderRFC);
            PurchaseOrder = PO==null?"": PO.Folio.ToString();
            Invoice = C.InvoiceFolio;
            InvoiceDate = C.InvoiceDate.ToString();
            InvoiceTotal = PO==null?"": string.Format("{0:c2}", PO.Total);
            Comment = "";
            Email = "";
            this.Company = PO.Company.LegalName;

        }

        public InvoiceNotification() { }
    }
}