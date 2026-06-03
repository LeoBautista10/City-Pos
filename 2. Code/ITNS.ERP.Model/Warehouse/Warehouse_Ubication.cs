using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Warehouse_Ubication : CommonTableTrackingWithId
    {
        public  Warehouse_Ubication()
        {
            this.Warehouse_LotItem = new HashSet<Warehouse_LotItem>();
        }
        public int WHS_WarehouseId_FK { get; set; }
        public string Ubication_X { get; set; }
        public string Ubication_Y { get; set; }
        public string Ubication_Z { get; set; }
        public decimal Volume { get; set; }
        public bool In_use { get; set; }
        public virtual Warehouse Warehouse { get; set; }
        public virtual ICollection<Warehouse_LotItem> Warehouse_LotItem { get; set; }
    }
}
