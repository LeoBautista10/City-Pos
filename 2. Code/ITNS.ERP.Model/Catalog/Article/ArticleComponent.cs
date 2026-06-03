using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class ArticleComponent :CommonTableTrackingWithId
    {
        public ArticleComponent()
        {
            
        }
        public int Parent_ArticleId_FK { get; set; }
        public int Soon_ArticleId_FK { get; set; }
        public decimal? Price { get; set; }
        public decimal? Quantity { get; set; }
        public virtual Article ParentArticle { get; set; }
        public virtual Article SoonArticle { get; set; }
    }
}
