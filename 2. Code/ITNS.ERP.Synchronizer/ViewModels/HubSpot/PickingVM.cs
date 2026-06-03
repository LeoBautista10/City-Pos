using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Synchronizer.ViewModels.HubSpot
{
    public class PickingVM
    {
        public string Estatus { get; set; }
        public string FolioPickingList { get; set; }
        public DateTime FechaPicking { get; set; }
        public string Venta { get; set; }
        public string Factura { get; set; }

        public PickingVM() { }

        public PickingVM(PickingList s)
        {
            this.Estatus = s.Sale_Status.Name;
            this.FolioPickingList = string.Format("{0}{1}", s.Sale.Company.CompanyStartFolio.PrefixPickingList, s.Folio);
            this.FechaPicking = s.Created_Date;
            this.Venta = string.Format("{0}{1}", s.Sale.Company.CompanyStartFolio.PrefixSale, s.Sale.Folio);

            var cont = s.PickingListItem.Select(a => a.CFDI_InvoiceItem.Select(b => b.Invoice.Folio).FirstOrDefault()).FirstOrDefault();
            this.Factura = cont == 0 ? string.Empty : string.Format("{0}{1}", s.Sale.Company.CompanyStartFolio.PrefixInvoice, s.PickingListItem.Select(a => a.CFDI_InvoiceItem.Select(b => b.Invoice.Folio).FirstOrDefault()).FirstOrDefault());

        }

    }
}
