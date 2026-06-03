using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.System.enums.Bank
{
   public enum StatusTransaction
    {
        Created=1,
        Authorized=2,
        Rejected=3,
        Deposit = 4,
        PendingToSend = 5
    }
}
