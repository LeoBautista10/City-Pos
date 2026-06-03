using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class ContractStatus
    {
        public ContractStatus()
        {
            this.Contract = new HashSet<Contract>();
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }
         
        public virtual ICollection<Contract> Contract { get; set; }
    }
}
