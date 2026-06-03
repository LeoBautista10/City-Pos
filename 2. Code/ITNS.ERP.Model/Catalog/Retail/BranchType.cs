using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class BranchType : CommonCat
    {
        public BranchType()
        {
            this.Warehouse = new HashSet<Warehouse>();
        }

        public bool NeedPriceList { get; set; }
        public virtual Company Company { get; set; }
        public virtual ICollection<Warehouse> Warehouse { get; set; }
    }
}
