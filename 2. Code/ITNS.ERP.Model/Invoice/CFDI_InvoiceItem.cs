using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class CFDI_InvoiceItem : CommonTableTrackingWithId
    {
        public CFDI_InvoiceItem()
        {
            this.CFDI_InvoiceItemTaxes = new HashSet<CFDI_InvoiceItemTaxes>();
        }

        public int InvoiceId_FK {get;set; }
        public int? SA_SaleItemId_FK { get; set; }
        public int? Pil_PickingItemId_FK { get; set; }
        public int? SA_POSItemId_FK { get; set; }
        public decimal Quantity { get; set; }
        public decimal? QuantityReturn { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal AverageCost { get; set; }
        public int Cat_ArticleId_FK { get; set; }
        public decimal Amount { get; set; }
        public decimal IVA { get; set; }
        public string Observations { get; set; }
        public string ImportRequest { get; set; }
        public decimal? RetentionAmount { get; set; }
        public decimal? RetentionLocalAmount { get; set; }
        public bool ZeroRate { get; set; }
        public decimal? Discount { get; set; }
        public virtual CFDI_Invoice Invoice { get; set; }
        public virtual SaleItem SaleItem { get; set; }
        public virtual PickingListItem PickingListItem { get; set; }
        public virtual Article Article { get; set; }
        public virtual SA_POSItems SA_POSItems { get; set; }
        public virtual ICollection<CFDI_InvoiceItemTaxes> CFDI_InvoiceItemTaxes { get; set; } 
        public virtual CFDI_CreditNoteExtraInfo CFDI_CreditNoteExtraInfo { get; set; }
    }
}
