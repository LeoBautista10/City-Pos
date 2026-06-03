using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Notification.Entities
{
    public class SendAttachmentInvoices
    {
        [NotificationEmailField("Customer")]
        public string Customer { get; set; }
        [NotificationEmailField("InvoiceNumber")]
        public string InvoiceNumber { get; set; }
        [NotificationEmailField("UUID")]
        public string UUID { get; set; }
        [NotificationEmailField("Sales")]
        public string Sales { get; set; }
        [NotificationEmailField("Company")]
        public string Company { get; set; }


        public SendAttachmentInvoices(string Customer,string InvoiceNumber,string UUID, string Sales, string  Company)
        {
            this.Customer = Customer;
            this.InvoiceNumber = InvoiceNumber;
            this.UUID = UUID;
            this.Sales = Sales;
            this.Company = Company;
        }

        public SendAttachmentInvoices() { }
    }
}
