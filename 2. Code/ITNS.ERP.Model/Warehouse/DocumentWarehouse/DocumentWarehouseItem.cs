using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class DocumentWarehouseItem : CommonTableTrackingWithId
    {
        public DocumentWarehouseItem()
        {
            this.DocumentWarehouseItemLot = new HashSet<DocumentWarehouseItemLot>();
        }

        public int DcW_DocumentWarehouseId_FK { get; set; }
        public int Cat_ArticleId_FK { get; set; }
        public decimal Quantity { get; set; }
        public string Observations { get; set; }
        public string SupplyObservations { get; set; }
        public decimal? ToleranceA { get; set; }
        public decimal? ToleranceB { get; set; }

        public virtual DocumentWarehouse DocumentWarehouse { get; set; }
        public virtual Article Article { get; set; }
        public virtual ICollection<DocumentWarehouseItemLot> DocumentWarehouseItemLot { get; set; }
    }
}