using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class ProviderAccountExpense : CommonTableTrackingWithId
    {
        public int Cat_ProviderId_FK { get; set; }
        public int Cat_AccountId_FK { get; set; }//Cuenta de gastos

        public virtual Provider Provider { get; set; }
        public virtual Account Account { get; set; }
    }
}