using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class InventorySellers
    {
        public InventorySellers() { }
        public int InventoryId_Fk { get; set; }
        public int UserId_Fk { get; set; }
        public decimal? Percentage { get; set; }
        public decimal? Quantity { get; set; }
        public virtual User User { get; set; }
        public virtual Inventory Inventory { get; set; }
    }
}
