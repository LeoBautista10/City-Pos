using ITNS.ERP.Model;
using System;
using System.Collections.Generic;

namespace ITNS.ERP.Web.ViewModels.Sync
{
    public class ManualPolicyItemVM
    {

        public int ManualPolicy_Id_FK { get; set; }
        public string Concept { get; set; }
        public int Cat_AccountId_FK { get; set; }
        public decimal Ammount { get; set; }
        public int MovementType { get; set; }

        public ManualPolicyItemVM(ManualPolicyItem m)
        {
        }

        public ManualPolicyItemVM() { }

    }
}