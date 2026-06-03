namespace ITNS.ERP.Model
{
    public class ArticleProductSpecification : CommonTableTracking
    {
        public ArticleProductSpecification()
        {
        }

        public int Cat_ArticleId_FK { get; set; }
        public int Cat_ProductSpecificationId_FK { get; set; }

        public virtual Article Article { get; set; }
        public virtual ProductSpecification ProductSpecification { get; set; }
    }
}
