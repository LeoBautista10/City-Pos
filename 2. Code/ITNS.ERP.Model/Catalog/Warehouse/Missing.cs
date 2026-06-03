using ITNS.ERP.Model;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Missing : CommonCat
    {
        public Missing()
        {
            this.InventoryDifference = new HashSet<InventoryDifference>();
        }

        public virtual Company Company { get; set; }
        public virtual ICollection<InventoryDifference> InventoryDifference { get; set; }
    }
}
