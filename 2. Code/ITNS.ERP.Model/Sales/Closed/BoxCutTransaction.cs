using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class BoxCutTransaction
    {
        public BoxCutTransaction()
        { }

        public int Bk_BankTransactionId_FK { get; set; }
        public int POS_BoxCutId_FK { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal Amount { get; set; } 
        public virtual BankTransaction BankTransaction { get; set; }
        public virtual BoxCut BoxCut { get; set; }
    }
}


