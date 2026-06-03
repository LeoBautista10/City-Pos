using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class PettyCash: CommonTableTracking
    {
        public int BankId_FK { get; set; } 
        public int PettyCashManagerId_FK { get; set; }///User
        public decimal CreditLimit { get; set; }
        public virtual User User { get; set; }
        public virtual Bank Bank { get; set; }
    }
}
