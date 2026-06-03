using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Pol_Diario : CommonCat
    {
        public Pol_Diario()
        { 
        }

        public virtual ICollection<BankTransaction> BankTransaction { get; set; }
        public virtual ICollection<CompanySystemAlteration> CompanySystemAlteration { get; set; }
        public virtual Company Company { get; set; }
    }
}
