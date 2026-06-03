using ITNS.ERP.Model;
using System;
using System.Collections.Generic;

namespace ITNS.ERP.Web.ViewModels.Sync
{
    public class CreateInvoicePolicyVM
    {

        public int InvoiceId { get; set; }
        public CreateInvoicePolicyVM(Policy m)
        {
            this.InvoiceId = Convert.ToInt32(m.InvoiceId);
        }

        public CreateInvoicePolicyVM() { }

    }
}