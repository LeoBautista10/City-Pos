using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class PackingBox_PickingItem : CommonTableTrackingWithId
    {
        public PackingBox_PickingItem()
        { }

        public int PB_PackingBoxId_FK { get; set; }
        public int PIL_PickingListItemLotId_FK { get; set; }
        public decimal Quantity { get; set; } 

        public virtual PackingBox PackingBox { get; set; }
        public virtual PickingListItemLot PickingListItemLot { get; set; }
    }
}
