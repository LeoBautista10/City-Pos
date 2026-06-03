namespace ITNS.ERP.Model
{
    public class ProductionData_HistoryArticle :  CommonTableTrackingWithId
    {
        public ProductionData_HistoryArticle()
        {
        }

        public int Prd_ProductionData_HistoryId_FK { get; set; }
        public int Car_ArticleId_FK { get; set; }
        public int Cat_ProviderId_FK { get; set; }
        public decimal Quantity { get; set; }


        public virtual ProductionData_History ProductionData_History { get; set; }
        public virtual Article Article { get; set; }
        public virtual Provider Provider { get; set; }
    }
}
