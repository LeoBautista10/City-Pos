using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class ArticlePrice : CommonTableTrackingWithId
    {
        public ArticlePrice()
        {
        }

        public int Cat_ArticleId_FK { get; set; }
        public int? Cat_CurrencyId_FK { get; set; }
        public int Index { get; set; }
        public string Name { get; set; }
        public decimal? Price { get; set; }
        public bool Active { get; set; }


        public virtual Article Article { get; set; }
        public virtual Currency Currency { get; set; }
        public virtual ICollection<ArticleCustomer> ArticleCustomer { get; set; }
    }
}
