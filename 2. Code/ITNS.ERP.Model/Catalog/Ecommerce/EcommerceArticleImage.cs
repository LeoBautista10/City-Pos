using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class EcommerceArticleImage : CommonTableTrackingWithId
    {
        public EcommerceArticleImage() { }
        public int Ecommerce_Cat_ArticleId_FK { get; set; }
        public string NameFile { get; set; }
        public bool Active { get; set; }
        public int Cat_ArticleOreiginalId_FK { get; set; } // IdOriginal del ERP
        public virtual Ecommerce_Cat_Article Ecommerce_Cat_Article { get; set; }
        public virtual Article Article { get; set; }
    }
}
