using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class ArticleSellerCenter:CommonTableTrackingWithId
    {
        public ArticleSellerCenter() {
        
        }

        public string SKU { get; set; }
        public int ArticleId_Fk  { get; set; }
        public int SellerCenterId_FK { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public bool Active { get; set; }
        public int? Gift_ArticleId_FK { get; set; }

        public virtual ExternalConnection ExternalConnection { get; set; }
        public virtual Model.Article Article { get; set; }
        public virtual Model.Article Article_gift { get; set; } 
    }
}
