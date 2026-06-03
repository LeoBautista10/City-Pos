using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Brand: CommonCat
    {
        public Brand() {
            this.Article = new HashSet<Article>();
            this.PurchaseOrderItem = new HashSet<PurchaseOrderItem>();
            this.POSItems_Denied = new HashSet<POSItems_Denied>();
            this.Parameters_LessPagoGroup = new HashSet<Parameters_LessPagoGroup>();
        }

        public int? BuyerId_FK { get; set; } 
        
        public virtual Company Company { get; set; }
        public virtual ICollection<Article> Article { get; set; }
        public virtual Buyers Buyers { get; set; }
        public virtual ICollection<PurchaseOrderItem> PurchaseOrderItem { get; set; }
        public virtual ICollection<POSItems_Denied> POSItems_Denied { get; set; }
        public virtual ICollection<Parameters_LessPagoGroup> Parameters_LessPagoGroup { get; set; }
    }
}
