using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class InventoryStatus
    {
        public InventoryStatus()
        {
            this.Inventory = new HashSet<Inventory>();
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }


        public virtual ICollection<Inventory> Inventory { get; set; }
    }
}
