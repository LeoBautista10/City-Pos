using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class AccountGroup : CommonCat
    {
        public AccountGroup()
        {
            this.Account = new HashSet<Account>();
        }
        public virtual Company Company { get; set; }
        public virtual ICollection<Account> Account { get; set; }
    }
}
