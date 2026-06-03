using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class TypeTransaction : CommonTableTrackingWithId
    {
        public TypeTransaction()
        {
            this.BankTransaction = new HashSet<BankTransaction>();
        }

        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Deposit { get; set; }
        public bool Active { get; set; }


        public virtual ICollection<BankTransaction> BankTransaction { get; set; }
    }
}
