using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class PolicyTemplate : CommonTableTrackingWithId
    {

        public PolicyTemplate()
        {
            this.PolicyItemTemplate = new HashSet<PolicyItemTemplate>();
        }

        public int Cat_CompanyId_FK { get; set; }

        public string Code { get; set; }
        public string Name { get; set; }
        public decimal Ammount { get; set; }
        public bool IsRecurrent { get; set; }
        public int PaymentApplicationDay { get; set; }

        public virtual Company Company { get; set; }

        public virtual ICollection<PolicyItemTemplate> PolicyItemTemplate { get; set; }


    }


    public class PolicyItemTemplate : CommonTableTrackingWithId
    {

        public PolicyItemTemplate()
        {
        }

        public int Pol_PolicyTemplateId_FK { get; set; }
        public int Cat_AccountId_FK { get; set; }
        public decimal Percent { get; set; }
        public int Type { get; set; }

        public virtual PolicyTemplate PolicyTemplate { get; set; }
        public virtual Account Account{ get; set; }
    }

}
