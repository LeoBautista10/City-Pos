using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class ProductSpecification : CommonCat
    {
        public ProductSpecification()
        {
            this.ArticleProductSpecification = new HashSet<ArticleProductSpecification>();
        }


        public virtual Company Company { get; set; }
        public virtual ICollection<ArticleProductSpecification> ArticleProductSpecification { get; set; }
    }
}
