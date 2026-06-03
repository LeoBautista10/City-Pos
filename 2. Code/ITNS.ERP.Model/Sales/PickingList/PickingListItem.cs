using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class PickingListItem : CommonTableTrackingWithId
    {
        public PickingListItem()
        {
            this.PickingListItemLot = new HashSet<PickingListItemLot>();
            this.CFDI_InvoiceItem = new HashSet<CFDI_InvoiceItem>();
            this.PickingListItemManifiesto = new HashSet<PickingListItemManifiesto>();
            this.PickingItem_DataLabel = new HashSet<PickingItem_DataLabel>();
        }

        public int Pil_PickingListId_FK { get; set; }
        public int SA_SaleItemId_FK { get; set; }
        public bool Kit { get; set; }
        public int? Cat_ArticleKitItemId_FK { get; set; }
        public decimal Quantity { get; set; }
        public string Observations { get; set; }
        public bool? Invoiced { get; set; }
        public decimal? AmountInvoiced { get; set; }
        public decimal? AssortedQuantity { get; set; }
        public DateTime? DateOfDelivery { get; set; }
        public bool Accepted { get; set; }
        public string ObservationAarehouse { get; set; }
        public bool AlternateInvoiceText { get; set; }
        public string InvoiceText { get; set; }
        public decimal? QuantityCases { get; set; }


        public virtual PickingList PickingList { get; set; }
        public virtual SaleItem SaleItem { get; set; }
        public virtual Article ArticleItem { get; set; }
        public virtual ICollection<PickingListItemLot> PickingListItemLot { get; set; }
        public virtual ICollection<CFDI_InvoiceItem> CFDI_InvoiceItem { get; set; }
        public virtual ICollection<PickingListItemManifiesto> PickingListItemManifiesto { get; set; }
        public virtual ICollection<PickingItem_DataLabel> PickingItem_DataLabel { get; set; }
    }
}
