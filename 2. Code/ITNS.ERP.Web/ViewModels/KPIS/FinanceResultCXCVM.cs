using ITNS.ERP.Web.ViewModels.Bank;
using ITNS.ERP.Web.ViewModels.Invoice;
using ITNS.ERP.Web.ViewModels.ProviderP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.KPIS
{
    public class FinanceResultCXCVM
    {
        public FinanceResultCXCVM() {
            InvoiceVM_list = new List<InvoiceVM>();
            BankTransactionVM_list = new List<BankTransactionVM>();
            PPInvoiceVM_list = new List<PPInvoiceVM>();
        } 

        public decimal SaldoIN { get; set; }
        public decimal SaldoFin { get; set; }
        public decimal SaldoProm { get; set; }
        public decimal Days { get; set; }
        public decimal Rotation { get; set; }
        public List<InvoiceVM> InvoiceVM_list { get; set; }
        public List<PPInvoiceVM> PPInvoiceVM_list { get; set; }
        public List<BankTransactionVM> BankTransactionVM_list { get; set; }
    }
}