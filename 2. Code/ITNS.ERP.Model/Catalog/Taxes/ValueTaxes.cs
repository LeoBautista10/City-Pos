using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class ValueTaxes: CommonTableTrackingWithId
    {
        public ValueTaxes()
        {
            this.Sale = new HashSet<Sale>();
            this.PPInvoice = new HashSet<PPInvoice>();
            this.CFDI_Invoice = new HashSet<CFDI_Invoice>();
            this.PurchaseOrder = new HashSet<PurchaseOrder>();
            this.PickingList = new HashSet<PickingList>();
            this.ArticleTaxes = new HashSet<ArticleTaxes>();
            this.CFDI_InvoiceItemTaxes = new HashSet<CFDI_InvoiceItemTaxes>();
            this.Warehouse = new HashSet<Warehouse>();
            this.CFDI_Invoice_RL = new HashSet<CFDI_Invoice>();
            this.PurchaseOrderTaxes = new HashSet<PurchaseOrderTaxes>();
        }

        public decimal Value { get; set; }       
        public bool Active { get; set; }
        public bool Percentage { get; set; }
        public int TaxesId_FK { get; set; }
        public int TaxClassId_FK { get; set; }
        public bool Iva { get; set; }
        public decimal IvaValue { get; set; }

        public string Label { get; set; }
        public virtual Taxes Taxes { get; set; }
        public virtual TaxClass TaxClass { get; set; }
        public virtual ICollection<Sale> Sale { get; set; }
        public virtual ICollection<PPInvoice> PPInvoice { get; set; }
        public virtual ICollection<CFDI_Invoice> CFDI_Invoice { get; set; }
        public virtual ICollection<CFDI_Invoice> CFDI_Invoice_RL { get; set; }
        public virtual ICollection<PurchaseOrder> PurchaseOrder { get; set; }
        public virtual ICollection<PickingList> PickingList { get; set; }
        public virtual ICollection<ArticleTaxes> ArticleTaxes { get; set; }
        public virtual ICollection<CFDI_InvoiceItemTaxes> CFDI_InvoiceItemTaxes { get; set; }
        public virtual ICollection<Warehouse> Warehouse { get; set; }
        public ICollection<PurchaseOrderTaxes> PurchaseOrderTaxes { get; set; }
    }
}
