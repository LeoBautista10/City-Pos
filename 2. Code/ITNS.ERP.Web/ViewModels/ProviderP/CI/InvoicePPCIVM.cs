using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.ProviderP.CI
{
    public class InvoicePPCIVM
    {
        public int Index { get; set; }
        public string Folio { get; set; }
        public string RFCProvider { get; set; }
        public string ProviderName { get; set; }
        public string Currency { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal Total { get; set; }
        public decimal? ToPay { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public string UUID { get; set; }
        public bool Gasto { get; set; }
        public bool NC { get; set; }
        public bool Pedimento { get; set; }
        public string TipoComprobante { get; set; }
        public string IVAP { get; set; }
        public decimal? IVA { get; set; }
        public string RetencionP { get; set; }
        public decimal? Retencion { get; set; }

        public PPInvoice PPInvoice  { get;set;}
        public InvoicePPCIVM() { }
    }
}