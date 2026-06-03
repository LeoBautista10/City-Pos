using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class LogSyncSellerCenterItem:CommonTableTrackingWithId
    {
        public LogSyncSellerCenterItem() 
        { 
        
        }

        public int LogSellerCenterId_FK { get; set; }
        public string OrderItemId { get; set; }//FolioOrder Item seller center
        public string SKU { get; set; } // SKU seller center
        public bool OperationSuccessful { get; set; }
        public string Comments { get; set; }

        public virtual LogSyncSellerCenter LogSyncSellerCenter { get; set; }
    }
}
