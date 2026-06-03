using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class InventoryWHS_Item : CommonTableTrackingWithId
    {
        
        public InventoryWHS_Item() {
          //  this.InventoryWHS_ItemSeries = new HashSet<InventoryWHS_ItemSeries>();
        }
        public int Inv_InventoryId_FK { get; set; }
        public int WHS_ItemId_Fk { get; set; }
        public decimal CurrentQuantity { get; set; }
        public virtual Inventory Inventory { get; set; }

        public virtual WarehouseItem WarehouseItem { get; set; }
        //public virtual ICollection<InventoryWHS_ItemSeries> InventoryWHS_ItemSeries { get; set; }
    }
}
