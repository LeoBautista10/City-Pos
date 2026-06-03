using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Purchases.PurchaseOrders
{
    public class PurchaseOrderTaxesVM
    {
        public int? PO_PurchaseOrderId { get; set; }
        public int? ValueTaxesId { get; set; }
        public decimal? ValueTax { get; set; }
        public bool Percentage { get; set; }
        public decimal? Total { get; set; }//Importe
        public string LabelTax { get; set; }
        public PurchaseOrderTaxesVM(Model.PurchaseOrderTaxes tax)
        {
            this.PO_PurchaseOrderId = tax.PO_PurchaseOrderId_FK;
            this.LabelTax = string.Format("{0} | {1} | {2}{3}", tax.ValueTaxes.TaxClass.Name, tax.ValueTaxes.Taxes.Name,  decimal.Round(tax.ValueTax,2), tax.Percentage?"%":"");
            this.ValueTaxesId = tax.ValueTaxesId_FK;
            this.ValueTax = tax.ValueTax;
            this.Percentage = tax.Percentage;
            this.Total = tax.Total;

                

        }

        public PurchaseOrderTaxesVM(Model.ValueTaxes tax)
        {
            this.ValueTaxesId = tax.Id;
            this.ValueTax = tax.Value;
            this.Percentage = tax.Percentage;
        }

        public PurchaseOrderTaxesVM() { }
    }
}