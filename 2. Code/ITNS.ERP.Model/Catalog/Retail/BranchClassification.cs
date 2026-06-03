using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class BranchClassification:CommonCat
    {
        public BranchClassification()
        {
            this.Warehouse = new HashSet<Warehouse>();
        }
        public virtual Company Company { get; set; }
        public virtual ICollection<Warehouse> Warehouse { get; set; }
    }
}
