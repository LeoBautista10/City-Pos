using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Warehouse_Reserved : CommonTableTracking
    {
        public Warehouse_Reserved()
        {
            this.Warehouse_Reserved_Historical = new HashSet<Warehouse_Reserved_Historical>();
        }

        public int WHS_WarehouseLotItemId_FK { get; set; }
        public decimal Quantity { get; set; }

        public virtual Warehouse_LotItem Warehouse_LotItem { get; set; }
        public virtual  ICollection<Warehouse_Reserved_Historical> Warehouse_Reserved_Historical { get; set; }
    }
}
