namespace ITNS.ERP.Model
{
    public class RequisitionItem : CommonTableTrackingWithId
    {
        public RequisitionItem()
        {
        }

        public int Req_RequisitionId_FK { get; set; }
        public int? Cat_ArticleId_FK { get; set; }
        public int? Req_ManualArticleId_FK { get; set; }
        public decimal Quantity { get; set; }
        public decimal? UnitCost { get; set; }
        public string Observations { get; set; }
        public int? Qtn_QuotationId_FK { get; set; }
        public int? PO_PurchaseOrderItemId_FK { get; set; }
        public int RE_ReceptionId_FK { get; set; }
        public int? UnitOfMeasureConversionId_FK { get; set; }
        public decimal? SuggestPrice { get; set; }
        public int? Cat_CostCenterId_FK { get; set; }

        public virtual Requisition Requisition { get; set; }
        public virtual Article Article { get; set; }
        public virtual Requisition_ManualArticle Requisition_ManualArticle { get; set; }
        public virtual Quotation Quotation { get; set; }
        public virtual PurchaseOrderItem PurchaseOrderItem { get; set; }
        public virtual UnitOfMeasureConversion UnitOfMeasureConversion { get; set; }
        public virtual CostCenter CostCenter { get; set; }
    }
}