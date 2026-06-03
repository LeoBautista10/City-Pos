using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class DocumentWarehouseItemLot : CommonTableTrackingWithId
    {
        public DocumentWarehouseItemLot()
        {
            this.ReturnDocumentWarehouseItem = new HashSet<ReturnDocumentWarehouseItem>();
            this.PlanningClose_Material = new HashSet<PlanningClose_Material>();
        }

        public int DcW_DocumentWarehouseItemId_FK { get; set; }
        public int WHS_WarehouseLotItemId_FK { get; set; }
        public decimal Quantity { get; set; }
        public decimal AverageCost { get; set; } 


        public virtual DocumentWarehouseItem DocumentWarehouseItem { get; set; }
        public virtual Warehouse_LotItem Warehouse_LotItem { get; set; }
        public virtual ICollection<ReturnDocumentWarehouseItem> ReturnDocumentWarehouseItem { get; set; }
        public virtual ICollection<PlanningClose_Material> PlanningClose_Material { get; set; }
    }
}