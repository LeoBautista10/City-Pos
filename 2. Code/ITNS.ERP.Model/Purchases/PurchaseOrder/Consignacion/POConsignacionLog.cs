using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class POConsignacionLog
    {
        public POConsignacionLog()
        {
            this.POConsignacionLogItem = new HashSet<POConsignacionLogItem>();
        }
        public int Id { get; set; }
        public decimal Last_Total { get; set; }
        public decimal New_Total { get; set; }
        public int PO_PurchaseOrderId_FK { get; set; }
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }
        public virtual User User { get; set; }
        public virtual PurchaseOrder PurchaseOrder { get; set; }
        public virtual ICollection<POConsignacionLogItem> POConsignacionLogItem { get; set; }
    }
}
