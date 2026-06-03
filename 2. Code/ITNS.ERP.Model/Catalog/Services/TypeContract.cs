using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class TypeContract : CommonCat
    {
        public TypeContract()
        {
            this.Contract = new HashSet<Contract>();
        } 

        public virtual Company Company { get; set; }
        public virtual ICollection<Contract> Contract { get; set; }
    }
}
