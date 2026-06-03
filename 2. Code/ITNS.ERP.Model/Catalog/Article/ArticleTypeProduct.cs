namespace ITNS.ERP.Model
{
    public class ArticleTypeProduct : CommonTableTracking
    {
        public ArticleTypeProduct()
        {
        }

        public int Cat_ArticleId_FK { get; set; }
        public int Sys_TypeProductId_FK { get; set; }

        public virtual Article Article { get; set; }
        public virtual TypeProduct TypeProduct { get; set; }
    }
}
