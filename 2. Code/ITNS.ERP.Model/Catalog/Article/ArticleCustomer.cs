namespace ITNS.ERP.Model
{
    public class ArticleCustomer : CommonTableTrackingWithId
    {
        public ArticleCustomer()
        {
        }

        public int Cat_ArticlePriceId_FK { get; set; }
        public int Cat_CustomerId_FK { get; set; }


        public virtual ArticlePrice ArticlePrice { get; set; }
        public virtual Customer Customer { get; set; }
    }
}
