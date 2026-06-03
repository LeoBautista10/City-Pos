using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.POS
{
    public class SA_POSPaymentsMethodExtraInfoVM
    {
        public int SA_POSPaymentsMethodId { get; set; }

        public string Referencia { get; set; }
        public string Folio { get; set; }
        public string UrlBarcode { get; set; }
        public string UrlPdf { get; set; }

        public SA_POSPaymentsMethodExtraInfoVM() { }
        public SA_POSPaymentsMethodExtraInfoVM(Model.SA_POSPaymentsMethodExtraInfo p) {
            this.SA_POSPaymentsMethodId = p.SA_POSPaymentsMethodId_FK;
            this.Referencia = p.Referencia;
            this.Folio = p.Folio;
            this.UrlBarcode = p.UrlBarcode;
            this.UrlPdf = p.UrlPdf;

        }
    }
}