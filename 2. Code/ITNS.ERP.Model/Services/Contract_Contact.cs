using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Contract_Contact : CommonTableTrackingWithId
    {
        public Contract_Contact()
        { }

        public int ContractId_FK { get; set; }
        public string Phone { get; set; }
        public string Name { get; set; }
        public string Emails { get; set; }
        public virtual Contract Contract { get; set; }
    }
}
