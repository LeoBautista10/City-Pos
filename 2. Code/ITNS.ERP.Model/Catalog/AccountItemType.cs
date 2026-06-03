using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class AccountItemType : CommonCat
    {
        public AccountItemType()
        {
            this.AccountType = new HashSet<AccountType>();

        }

        public virtual Company Company { get; set; }
        public virtual ICollection<AccountType> AccountType { get; set; }
    }
}
