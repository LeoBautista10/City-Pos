using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.DATR.Accounts.Queries
{
    #region Transactions
    public class DATRGetAccountTransactionsVM<T>
    {
        public List<T> Transaction { get; set; }
    }

    public class DATRGetAccountTransactionMT940ReportVM
    {
        public string name { get; set; }
        public string report { get; set; }
        public string format { get; set; }

    }

    #endregion

    #region Transaction
    public class DATRGetAccountTransactionVM
    {
        public string TransactionId { get; set; }
        public string IdDescription { get; set; }
        public string OperationType { get; set; }
        public string SequenceId { get; set; }
        public string TransactionReference { get; set; }
        public string Description { get; set; }
        public string AccountIndicator { get; set; }
        public string Status { get; set; }
        public object BookingDateTime { get; set; }
        public string TransactionInformation { get; set; }
        public int NatureId { get; set; }
        public object TransactionDate { get; set; }
        public DATRGetAccountTransactionAmountVM Amount { get; set; }
        public DATRGetAccountTransactionBalanceVM Balance { get; set; }
        public DATRGetAccountTransactionMerchantDetailsVM MerchantDetails { get; set; }
    }

    #endregion

    #region TransactionSPEI
    public class DATRGetAccountTransactionSPEIVM : DATRGetAccountTransactionVM
    {
        public string AccountNumber { get; set; }
        public string ExternalReference { get; set; }
        public string TransactionType { get; set; }
        public string BankReference { get; set; }
        public string PersonReference { get; set; }

    }
    #endregion

    #region TransactionTEFT
    public class DATRGetAccountTransactionTEFTVM
    {
        public string OperationNumber { get; set; }
        public long ReceptionDate { get; set; }
        public DATRGetAccountTransactionBankReference BankReference { get; set; }
        public string IssuerAccountNumber { get; set; }
        public string IssuerName { get; set; }
        public int Amount { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public string StatusDetail { get; set; }
        public string RecipientClabe { get; set; }
        public string RecipientAccountNumber { get; set; }

    }
    #endregion

    public class DATRGetAccountTransactionAmountVM
    {
        public decimal Amount { get; set; }
        public string Currency { get; set; }
    }

    public class DATRGetAccountTransactionBalanceVM
    {
        public string AccountIndicator { get; set; }
        public string Type { get; set; }
        public decimal CurrentBalance { get; set; }
        public string Currency { get; set; }
    }

    public class DATRGetAccountTransactionMerchantDetailsVM
    {
        public string MerchantName { get; set; }
        public string MerchantActivity { get; set; }
    }
    public class DATRGetAccountTransactionBankReference
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }

}
