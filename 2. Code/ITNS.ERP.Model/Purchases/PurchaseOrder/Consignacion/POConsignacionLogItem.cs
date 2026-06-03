using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class POConsignacionLogItem
    {

        public POConsignacionLogItem()
        { 
        }
        public int Id { get; set; }
        public int POConsignacionLogId { get; set; }
        public int PurchaseOrderItemId { get; set; }
        public decimal Last_UnitCost { get; set; } 
        public decimal new_UnitCost { get; set; } 
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }
        public virtual PurchaseOrderItem PurchaseOrderItem { get; set; }
        public virtual POConsignacionLog POConsignacionLog { get; set; }
    }
}
