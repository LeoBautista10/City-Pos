using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Invoice.Reports
{
    public class ReportForCustomerVM
    {
        public int Id { get; set; }
        public string Customer { get; set; }

        public List<InvoiceReportVM> LstInvoice { get; set; }

        public ReportForCustomerVM(int Id, string customer)
        {
            this.Id = Id;
            this.Customer = customer;

        }
        public ReportForCustomerVM() { }
    }
}