using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class BoxCutWithdrawal
    {
        public BoxCutWithdrawal()
        { }

        public int POS_BoxCutId_FK { get; set; }
        public int POS_WithdrawalId_FK { get; set; }

        public virtual BoxCut BoxCut { get; set; }
        public virtual Withdrawal Withdrawal { get; set; }
    }
}
