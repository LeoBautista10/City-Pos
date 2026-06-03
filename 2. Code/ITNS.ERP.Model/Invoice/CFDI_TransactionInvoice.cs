using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class CFDI_TransactionInvoice
    {
        public CFDI_TransactionInvoice()
        { }

        public int Bk_BankTransactionId_FK { get; set; }
        public int CFDI_InvoiceId_FK { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal Amount { get; set; }
        public decimal? ToPay { get; set; }

        public virtual BankTransaction BankTransaction { get; set; }
        public virtual CFDI_Invoice Invoice { get; set; }
    }
}
