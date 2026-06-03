using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Buyers : CommonCat
    {
        public Buyers()
        {
            this.Brand = new HashSet<Brand>();
            this.PurchaseOrderItem = new HashSet<PurchaseOrderItem>();
            this.Logistic = new HashSet<Logistic>();
        }
        public bool Foreign { get; set; }
        public virtual Company Company { get; set; }
        public virtual ICollection<Brand> Brand { get; set; }
        public virtual ICollection<PurchaseOrderItem> PurchaseOrderItem { get; set; }
        public virtual ICollection<Logistic> Logistic { get; set; }
    }
}
