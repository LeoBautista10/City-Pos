using ITNS.ERP.Web.ViewModels.ProviderP;
using ITNS.ERP.Web.ViewModels.Purchases.Receptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Purchases.ComInvoice
{
    public class ComInvoiceVM
    {
        public ComInvoiceVM()
        {
            PPInvoiceVM = new List<ProviderP.PPInvoiceVM>();
            ReceptionVM = new List<Receptions.ReceptionVM>(); 
        }

        public string PPInvoce { get; set; }
        public string Reception { get; set; }
        public List<PPInvoiceVM> PPInvoiceVM;
        public List<ReceptionVM> ReceptionVM;
    }
}