using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class PackingBox_WarehouseItem : CommonTableTrackingWithId
    {
        public PackingBox_WarehouseItem()
        { }

        public int PB_PackingBoxId_FK { get; set; }
        public int WHS_WarehouseLotItemId_FK { get; set; }
        public decimal Quantity { get; set; }

         
        public virtual Warehouse_LotItem Warehouse_LotItem { get; set; } 
        public virtual PackingBox PackingBox { get; set; }
    }
}
