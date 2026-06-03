using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class InventoryFile : CommonTableTrackingWithId
    {
        public InventoryFile() { }
        public int InventoryId_FK { get; set; }
        public string Name { get; set; }
        public virtual Inventory Inventory { get; set; }
    }
}
