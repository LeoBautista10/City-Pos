using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class ReturnDocumentWarehouse : CommonTableTrackingWithId
    {
        public ReturnDocumentWarehouse()
        {
            this.ReturnDocumentWarehouseItem = new HashSet<ReturnDocumentWarehouseItem>();
        }

        public int DcW_DocumentWarehouseId_FK { get; set; }
        public int Folio { get; set; }


        public virtual DocumentWarehouse DocumentWarehouse { get; set; }
        public virtual ICollection<ReturnDocumentWarehouseItem> ReturnDocumentWarehouseItem { get; set; }
    }
}