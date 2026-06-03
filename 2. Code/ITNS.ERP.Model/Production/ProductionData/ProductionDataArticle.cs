namespace ITNS.ERP.Model
{
    public class ProductionDataArticle :  CommonTableTrackingWithId
    {
        public ProductionDataArticle()
        {
        }

        public int Prd_ProductionDataId_FK { get; set; }
        public int Car_ArticleId_FK { get; set; }
        public int Cat_ProviderId_FK { get; set; }
        public decimal Quantity { get; set; }


        public virtual ProductionData ProductionData { get; set; }
        public virtual Article Article { get; set; }
        public virtual Provider Provider { get; set; }
    }
}
