using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public  class PPTransactionDevolution
    {
        public PPTransactionDevolution()
        { }

        public int Bk_BankTransactionId_FK { get; set; }
        public int PP_InvoiceId_FK { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal Amount { get; set; }
        public bool Advance { get; set; }

        public virtual BankTransaction BankTransaction { get; set; }
        public virtual PPInvoice PPInvoice { get; set; }
    }
}

