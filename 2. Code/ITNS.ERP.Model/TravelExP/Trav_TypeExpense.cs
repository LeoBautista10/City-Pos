using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Trav_TypeExpense : CommonTableTrackingWithId
    {
        public Trav_TypeExpense()
        {
            this.Trav_Invoice = new HashSet<Trav_Invoice>();
        }
        public string Code { get; set; }
        public string Name { get; set; }
        public ITNS.ERP.Model.System.enums.TravelExP.TypeDep TypeDep { get; set; }
        public decimal RulesNational { get; set; }
        public decimal RulesForeign { get; set; }
        public string Comments { get; set; }

        public int Cat_AccountId_FK { get; set; }
        public int? Cat_AccountNDId_FK { get; set; }
        public int Cat_CompanyId_FK { get; set; }
        public bool Active { get; set; }
        public bool Days { get; set; }


        public virtual Company Company { get; set; }
        public virtual Account Account { get; set; }
        public virtual Account AccountND { get; set; }
        public virtual ICollection<Trav_Invoice> Trav_Invoice { get; set; }
    }
}
