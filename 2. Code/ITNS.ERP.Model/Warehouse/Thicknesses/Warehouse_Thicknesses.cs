using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Warehouse_Thicknesses : CommonTableTrackingWithId
    {
        public Warehouse_Thicknesses()
        {
            this.Warehouse_ThicknessesItem = new HashSet<Warehouse_ThicknessesItem>();
            this.Warehouse_Thicknesses_Historical = new HashSet<Warehouse_Thicknesses_Historical>();
        }

        public int WHS_WarehouseLotItemId_FK { get; set; }
        public int DcW_DocumentWarehouseId_FK { get; set; }
        public int Plates { get; set; }
        public int PlatesToRead { get; set; }
        public decimal ToleranceA { get; set; }
        public decimal ToleranceB { get; set; }
        public string MachineName { get; set; }

        public virtual Warehouse_LotItem Warehouse_LotItem { get; set; }
        public virtual DocumentWarehouse DocumentWarehouse { get; set; }
        public virtual ICollection<Warehouse_ThicknessesItem> Warehouse_ThicknessesItem { get; set; }
        public virtual ICollection<Warehouse_Thicknesses_Historical> Warehouse_Thicknesses_Historical { get; set; }
    }
}
