using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class RegionDestination : CommonCat
    {
        public RegionDestination() {
            this.PurchaseOrder = new HashSet<PurchaseOrder>();
        }
        public virtual Company Company { get; set; }
        public virtual ICollection<PurchaseOrder> PurchaseOrder { get; set; }
    }
}
