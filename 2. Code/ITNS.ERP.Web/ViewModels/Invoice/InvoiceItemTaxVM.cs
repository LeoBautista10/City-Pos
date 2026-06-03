using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Invoice
{
    public   class InvoiceItemTaxVM
    {
        public InvoiceItemTaxVM() { }
        public string Class { get; set; }
        public string CodeTax { get; set; }
        public string TaxName { get; set; }
        public string TaxLabel { get; set; }
        public string Tax { get; set; }
        public decimal Value { get; set; }
        public decimal Total { get; set; }
        public bool Percentage { get; set; }
        public decimal Import { get; set; }
        public decimal BaseOperation { get; set; }
        public InvoiceItemTaxVM(CFDI_InvoiceItemTaxes Tax)
        {

            this.CodeTax = Tax.ValueTaxes.Taxes.Code;
            this.Class = Tax.ValueTaxes.TaxClass.Name;
            this.TaxName = Tax.ValueTaxes.Taxes.Name;
            this.TaxLabel = Tax.ValueTaxes.Label;

            this.Tax = string.Format("{0} {1}", Tax.ValueTaxes.TaxClass.Name, Tax.ValueTaxes.Taxes.Name);


            this.Value = Tax.Value;
            this.Percentage = Tax.Percentage;
            if (Tax.Percentage)
            {
                this.BaseOperation = Tax.CFDI_InvoiceItem.Quantity * Tax.CFDI_InvoiceItem.UnitPrice;
                this.Tax += " Base: " + string.Format("{0:c2}", Tax.CFDI_InvoiceItem.Quantity * Tax.CFDI_InvoiceItem.UnitPrice);
                //this.Total = (Tax.CFDI_InvoiceItem.Quantity * Tax.CFDI_InvoiceItem.UnitPrice) * (Tax.Value / 100);
            }
            else
            {
                this.Tax += " Base: " + string.Format("{0:n2}", Tax.CFDI_InvoiceItem.Quantity);
                this.BaseOperation = Tax.CFDI_InvoiceItem.Quantity;
                //this.Total = (Tax.CFDI_InvoiceItem.Quantity * Tax.Value);
            }
            this.Total = Tax.Total;

            this.Import = Tax.Total;

        }
    }
}