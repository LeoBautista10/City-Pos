using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class ReturnDocumentWarehouseItem : CommonTableTrackingWithId
    {
        public ReturnDocumentWarehouseItem()
        {
        }

        public int DcW_ReturnDocumentWarehouseId_FK { get; set; }
        public virtual int DcW_DocumentWarehouseItemLotId_FK { get; set; }
        public decimal Quantity { get; set; }


        public virtual ReturnDocumentWarehouse ReturnDocumentWarehouse { get; set; }
        public virtual DocumentWarehouseItemLot DocumentWarehouseItemLot { get; set; }
    }
}