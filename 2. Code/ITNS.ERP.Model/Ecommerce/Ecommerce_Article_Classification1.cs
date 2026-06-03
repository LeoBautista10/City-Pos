using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model 
{
    public class Ecommerce_Article_Classification1 : CommonTableTrackingWithId
    {
        public int Ecommerce_Cat_ArticleId_FK { get; set; }
        public int Cat_ArticleId_FK { get; set; } // IdOriginal del ERP
        public int Cat_Classification_1Id_FK { get; set; }
        public decimal Existence { get; set; }

        public virtual Ecommerce_Cat_Article EcommerceArticle { get; set; }
        public virtual Article Article { get; set; }
        public virtual Ecommerce_Classification_1 Ecommerce_Classification_1 { get; set; }
    }
}
