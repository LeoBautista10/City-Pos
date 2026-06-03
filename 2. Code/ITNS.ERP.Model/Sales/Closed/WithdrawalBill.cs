using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class WithdrawalBill : CommonTableTrackingWithId
    {
        public WithdrawalBill() { }

        public int POS_WithdrawalId_FK { get; set; }

        public int Cat_CurrencyBillId_FK { get; set; }
        public decimal Total { get; set; } 

        public virtual CurrencyBill CurrencyBill { get; set; }
        public virtual Withdrawal Withdrawal { get; set; }
    }
}
