using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class ManualPolicyItem : CommonTableTrackingWithId
    {
        public ManualPolicyItem()
        {
        }
        public int ManualPolicy_Id_FK { get; set; }
        public string Concept { get; set; }
        public int Cat_AccountId_FK { get; set; }
        public decimal Ammount { get; set; }
        public int MovementType { get; set; }

        public virtual ManualPolicy ManualPolicy { get; set; }

    }
}
