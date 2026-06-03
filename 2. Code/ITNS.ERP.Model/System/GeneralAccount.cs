using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class GeneralAccount : CommonTableTrackingWithId
    {
        public GeneralAccount()
        {
            this.CompanyGeneralAccount = new HashSet<CompanyGeneralAccount>();
        }

        public string Name { get; set; }
        public string Group { get; set; }
        public bool Active { get; set; }


        public virtual ICollection<CompanyGeneralAccount> CompanyGeneralAccount { get; set; }
    }
}
