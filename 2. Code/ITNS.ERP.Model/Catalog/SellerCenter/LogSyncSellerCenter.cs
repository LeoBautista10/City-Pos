using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class LogSyncSellerCenter:CommonTableTrackingWithId
    {

        public LogSyncSellerCenter() {
            this.LogSyncSellerCenterItem = new HashSet<LogSyncSellerCenterItem>();
        }

        public int Cat_CompanyId_FK { get; set; }   
        public int Cat_SellerCenterId_FK { get; set; }
        public string OrderFolio { get; set; }
        public bool AddModify { get; set; }//Add=true Modifi=false
        public bool OperationSuccessful { get; set; }
        public string Comments { get; set; }    
        
        public virtual ICollection<LogSyncSellerCenterItem> LogSyncSellerCenterItem { get; set; }
        public virtual Company Company { get; set; }
        public virtual ExternalConnection ExternalConnection { get; set; }

    }
}
