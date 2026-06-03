
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class PickingListItemLot : CommonTableTrackingWithId
    {
        public PickingListItemLot()
        {
            this.PackingBox_PickingItem = new HashSet<PackingBox_PickingItem>();
        }
        public int? Pil_PickingListItemId_FK { get; set; }
        public int? Pil_PickingListManifiestoId_FK { get; set; }
        public int WHS_WarehouseLotItemId_FK { get; set; }
        public decimal Quantity { get; set; }
        

        public virtual PickingListItem PickingListItem { get; set; }
        public virtual PickingListItemManifiesto PickingListItemManifiesto { get; set; }
        public virtual Warehouse_LotItem Warehouse_LotItem { get; set; }
        public virtual ICollection<PackingBox_PickingItem> PackingBox_PickingItem { get; set; }
    }
}
