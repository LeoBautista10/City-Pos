using ITNS.ERP.Web.ViewModels.Invoice.InvoiceTaxDirect;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Invoice.CI
{
    public class InvoiceCIVM: InvoiceTaxDirectVM
    {
        public string UUID { get; set; }
        public string Customer { get; set; }
        public string Seller { get; set; }
        public string Currency { get; set; }
        public string PaymentTerms { get;set; }
        public string WayToPay { get; set; }
        public string PayMethod { get; set; }
        public decimal? SubTotal { get; set; }
        public decimal? Total { get; set; }
        public decimal? TotalTaxes { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public int Index { get; set; }
        public string CreatedUser { get; set; }
        public int CreatedUserId { get; set; }
       public Model.ValueTaxes TaxData { get; set; }
        public InvoiceCIVM() { }
    }
}