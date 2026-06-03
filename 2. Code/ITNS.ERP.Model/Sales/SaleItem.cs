using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class SaleItem : CommonTableTrackingWithId
    {
        public SaleItem()
        {
            this.PickingListItem = new HashSet<PickingListItem>();
            this.PlanningHead = new HashSet<PlanningHead>();
            this.CFDI_InvoiceItem = new HashSet<CFDI_InvoiceItem>();
            this.ExitNoteItem = new HashSet<ExitNoteItem>();
            this.LogisticOVProgram = new HashSet<LogisticOVProgram>();
            this.LogisticAcuse = new HashSet<LogisticAcuse>();
            this.LogisticAcuseFiles = new HashSet<LogisticAcuseFiles>();
            


        }

        public int SA_SaleId_FK { get; set; }
        public int Index { get; set; }
        public int Cat_ArticleId_FK { get; set; }
        public int Cat_UnitOfMeasureId_FK { get; set; }
        public bool Produce { get; set; }
        public decimal Quantity { get; set; }
        public decimal LastPrice { get; set; }
        public decimal UnitPrice { get; set; }
        public string Comments { get; set; }
        public bool? SoldOut { get; set; }
        public bool? Invoiced { get; set; }
        public decimal QuantityPickingList { get; set; }
        public decimal QuantityInvoiced { get; set; }
        public DateTime RequiredDate { get; set; }
        public bool FreePrice { get; set; }
        public bool ZeroRate { get; set; }
        //public int? UnitOfMeasureConversionId_FK { get; set; }
        public decimal? QuantityCases { get; set; }
        public bool? Deleted { get; set; }

        public virtual Sale Sale { get; set; }
        public virtual Article Article { get; set; }
        public virtual UnitOfMeasure UnitOfMeasure { get; set; }
       // public virtual UnitOfMeasureConversion UnitOfMeasureConversion { get; set; }
        public virtual ICollection<PickingListItem> PickingListItem { get; set; }
        public virtual ICollection<PlanningHead> PlanningHead { get; set; }
        public virtual ICollection<CFDI_InvoiceItem> CFDI_InvoiceItem { get; set; }
        public virtual ICollection<ExitNoteItem> ExitNoteItem { get; set; }
        public virtual ICollection<LogisticOVProgram> LogisticOVProgram { get; set; }
        public virtual ICollection<LogisticAcuse> LogisticAcuse { get; set; }
        public virtual ICollection<LogisticAcuseFiles> LogisticAcuseFiles { get; set; }
    }
}