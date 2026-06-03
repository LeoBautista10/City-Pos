using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class PPTransactionInvoice
    {
        public PPTransactionInvoice()
        { }

        public int Bk_BankTransactionId_FK { get; set; }
        public int PP_InvoiceId_FK { get; set; }
        public decimal ExchangeRate { get; set; } 
        public decimal Amount { get; set; }
        public bool Warranty { get; set; }
        public virtual BankTransaction BankTransaction { get; set; }
        public virtual PPInvoice PPInvoice { get; set; }
    }
}

