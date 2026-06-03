using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Warehouse_Lot : CommonTableTrackingWithId
    {
        public Warehouse_Lot()
        {
            this.Warehouse_LotItem = new HashSet<Warehouse_LotItem>();
        }

        public int WHS_WarehouseItemId_FK { get; set; }
        public int Lot { get; set; }
        public bool TemporaryImport { get; set; }
        public decimal UnitCost { get; set; }
        public bool IntegratedCost { get; set; }

  

        public virtual WarehouseItem WarehouseItem { get; set; }
        public virtual ICollection<Warehouse_LotItem> Warehouse_LotItem { get; set; }
        public virtual Warehouse_LotPallet Warehouse_LotPallet { get; set; }

    }
}
