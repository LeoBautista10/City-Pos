using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class PackingBox : CommonTableTrackingWithId
    {
        public PackingBox() {

            this.PackingBox_File = new HashSet<PackingBox_File>();
            this.PackingBox_PickingItem = new HashSet<PackingBox_PickingItem>();
            this.PackingBox_WarehouseItem = new HashSet<PackingBox_WarehouseItem>();
            this.PackingBox_ShipTo = new HashSet<PackingBox_ShipTo>();
            this.PackingBoxLog = new HashSet<PackingBoxLog>();
        }

        public int PackingBoxStatusId_FK { get; set; }
        public int PickingListId_FK { get; set; }
        public int? ProviderId_FK { get; set; }
        public int Folio { get; set; }
        public decimal? Weight { get; set; }
        public string NoTracking { get; set; } 


        public virtual PackingBoxStatus PackingBoxStatus { get; set; }
        public virtual PickingList PickingList { get; set; }
        public virtual Provider Provider { get; set; }

        public virtual ICollection<PackingBox_File> PackingBox_File { get; set; }
        public virtual ICollection<PackingBox_PickingItem> PackingBox_PickingItem { get; set; }
        public virtual ICollection<PackingBox_WarehouseItem> PackingBox_WarehouseItem { get; set; }
        public virtual ICollection<PackingBox_ShipTo> PackingBox_ShipTo { get; set; }
        public virtual ICollection<PackingBoxLog> PackingBoxLog { get; set; }
    }
}
