using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class PurchaseOrderItem : CommonTableTrackingWithId
    {
        public PurchaseOrderItem()
        {
            this.RequisitionItem = new HashSet<RequisitionItem>();
            this.WarehousePOItem_Historical = new HashSet<WarehousePOItem_Historical>();
            this.POConsignacionLogItem = new HashSet<POConsignacionLogItem>();
        }

        public int PO_PurchaseOrderId_FK { get; set; }
        public int? Cat_ArticleId_FK { get; set; }
        public int? Req_ManualArticleId_FK { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public decimal ActualAverageUnitCost { get; set; }
        public decimal LastPurchaseCost { get; set; }
        public decimal SubTotal { get; set; }
        public string ObservationsProvider { get; set; }
        public decimal CurrentQuantity { get; set; }
        public bool? Completed { get; set; }
        public string DescriptionService { get; set; }
        public int? UnitOfMeasureConversionId_FK { get; set; }
        public decimal? RetentionAmount { get; set; }
        public int? Cat_BrandId_FK { get; set; }
        public int? Cat_BuyerId_FK { get; set; }
        public decimal? Markup { get; set; }
        public bool Hidden { get; set; }
        public int? TotalCases { get; set; }

        public virtual PurchaseOrder PurchaseOrder { get; set; }
        public virtual Article Article { get; set; }
        public virtual Requisition_ManualArticle Requisition_ManualArticle { get; set; }
        public virtual ICollection<RequisitionItem> RequisitionItem { get; set; }
        public virtual ICollection<ReceptionItem> ReceptionItem { get; set; }
        public virtual ICollection<POConsignacionLogItem> POConsignacionLogItem { get; set; }

        public virtual UnitOfMeasureConversion UnitOfMeasureConversion { get; set; }

        public virtual ICollection<WarehousePOItem_Historical> WarehousePOItem_Historical { get; set; }
        public virtual Brand Brand { get; set; }
        public virtual Buyers Buyers { get; set; }
    }
}