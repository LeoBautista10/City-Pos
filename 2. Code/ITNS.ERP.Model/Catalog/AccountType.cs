using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class AccountType : CommonCat
    {
        public AccountType()
        {
            //this.Account = new HashSet<Account>();

        }

        public int Cat_AccountItemTypeId_FK { get; set; }
        public virtual Company Company { get; set; }
        public virtual AccountItemType AccountItemType { get; set; }
        //public virtual ICollection<Account> Account { get; set; }
    }
}
