using ITNS.ERP.Services.Stamped.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales
{
    public class ProjectResumeItem
    {
        public int Consecutive { get; set; }
        public int Cycle { get; set; }
        public string TypePayment { get; set; }
        public string Number { get; set; }
        public decimal TotalEstimated { get; set; }
        public decimal EsVSCon { get; set; }
        public decimal AA { get; set; }
        public decimal GuaranteeFund { get; set; }
        public decimal Subtotal { get; set; }
        public decimal IVA { get; set; }
        public decimal TotalPay { get; set; }
        public DateTime Create { get; set; }
        public int FolioSale { get; set; } 
        public int FolioInvoices { get; set; }
        public bool? invoiced { get; set; }
        public ProjectResumeItem(Model.PickingList p, decimal TAX_Iva)
        {
            var Invoice = p.PickingListItem.Select(a => a.CFDI_InvoiceItem).FirstOrDefault();

            this.Create = Invoice.Select(a => a.Invoice.Created_Date).FirstOrDefault();
            this.FolioInvoices = Invoice.Select(a => a.Invoice.Folio).FirstOrDefault();
            this.FolioSale = Invoice.Select(a => a.SaleItem.Sale.Folio).FirstOrDefault();

            this.TotalEstimated= Tofixed._Tofixed(p.PickingListItem_ProjectGroupItem.Sum(a => a.Quantity * a.Sale_ProjectGroupItem.UnitPrice), 2);
            this.Subtotal= Tofixed._Tofixed(p.PickingListItem_ProjectGroupItem.Sum(a => a.Quantity * a.Sale_ProjectGroupItem.UnitPrice), 2);
            if (!p.Sale.Customer.Foreign && p.Sale.CustomerShipTo.TypeOperationId != 1)
                this.IVA =Tofixed._Tofixed( (Subtotal* TAX_Iva) / 100,2);

            this.TotalPay =Tofixed._Tofixed( this.Subtotal + this.IVA,2);

            //s.Sale_ProjectGroup.Sum(a => a.Sale_ProjectGroupItem.Sum(b => b.SubTotal));

            var TotalVenta =Tofixed._Tofixed( p.Sale.Sale_ProjectConcept.Sum(a => a.Sale_ProjectConceptItem.Sum(b => b.SubTotal)),2);

            this.EsVSCon =Tofixed._Tofixed( (this.Subtotal * 100) / TotalVenta,2);

            this.invoiced = p.Invoiced;

        }
        public ProjectResumeItem()
        {

        }
    }
}
 