using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Contract_Notification : CommonTableTrackingWithId
    {
        public Contract_Notification()
        { }

        public int ContractId_FK { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public string Emails { get; set; }
        public virtual Contract  Contract { get; set; }
    }
}
