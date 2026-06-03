namespace ITNS.ERP.Model
{
    public class RequestQuotationPurchasesItems:CommonTableTrackingWithId
    {
        public RequestQuotationPurchasesItems() { } 

        public int RQ_RequestQuotationID_FK { get; set; } 
        public int RQ_MaterialID_FK { get; set; } 
        public int RQ_ProviderID_FK { get; set; }
        public decimal? CostFreeOnBoard { get; set; }
        public decimal? AmountQuoted { get; set; }
        public int? DeliveryTime { get; set; }
        public int? SampleDeliveryTime { get; set; }
        public decimal? CalculationOfMaterial { get; set; }
        public decimal? CostFree { get; set; }
        public virtual RequestQuotation RequestQuotation { get; set; }
        public virtual Article Article { get; set; }
        public virtual Provider Provider { get; set; }
    }
}
