using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class ManualPolicy : CommonTableTrackingWithId
    {

        public ManualPolicy()
        {
            this.ManualPolicyItem = new HashSet<ManualPolicyItem>();
        }
        public string Concept { get; set; }
        public decimal Ammount { get; set; }
        public int Cat_CompanyId_FK { get; set; }
        public int Cat_PolicyType_Id_FK { get; set; }
        public int Sys_PolicyProcessTypeId_FK { get; set; }
        public int? OriginalERPOperation { get; set; }
        public int? OriginalReferenceId { get; set; }

        public virtual Company Company { get; set; }
        public virtual PolicyType PolicyType { get; set; }
        public virtual PolicyProcessType PolicyProcessType { get; set; }

        public virtual ICollection<ManualPolicyItem> ManualPolicyItem { get; set; }


    }
}
