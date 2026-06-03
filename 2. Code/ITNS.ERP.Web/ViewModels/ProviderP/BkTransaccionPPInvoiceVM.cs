using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.ProviderP
{
    public class BkTransaccionPPInvoiceVM
    {
        public BkTransaccionPPInvoiceVM() { }
        public int  Id { get; set; }
        public int ProviderId { get; set; }
        public int TypeInvoiceId { get; set; }
        public int ExpenseAccountId { get; set; }
        public string Provider { get; set; }
        public string TypeInvoice { get; set; }
        public string ExpenseAccount { get; set; }
        public decimal InvoiceAmount { get; set; }
        public string BranchJson { get; set; }
        public string Branch { get; set; }
        public HttpPostedFileBase Xml { get; set; }
        public HttpPostedFileBase PDF { get; set; }
        public HttpPostedFileBase Other { get; set; } 
        public string S_Xml { get; set; }
        public string S_PDF { get; set; }
        public string S_Other { get; set; }
        public List<string> BranchList { get; set; }

        public string Folio { get; set; }
        public int CurrencyId { get; set; }
        public string Currency { get; set; } 
        public DateTime? InvoiceDateTime { get; set; }
        public BkTransaccionPPInvoiceVM(Model.PPTransactionInvoice pp)
        {
            this.Id = pp.PP_InvoiceId_FK;
            this.ProviderId = pp.PPInvoice.Cat_ProviderId_FK;
            this.TypeInvoiceId = pp.PPInvoice.Cat_TypeInvoiceId_FK.Value;
            this.ExpenseAccountId = pp.PPInvoice.Cat_AccountExpense_Id_FK.Value;
            this.InvoiceAmount = pp.PPInvoice.AmountMXN;

            this.CurrencyId = pp.PPInvoice.Cat_CurrencyId_FK;
            this.Currency = pp.PPInvoice.Currency.Code;
            this.InvoiceDateTime = pp.PPInvoice.InvoiceDate;
            this.Folio = pp.PPInvoice.InvoiceFolio;

            this.TypeInvoice = pp.PPInvoice.TypeInvoiceProvider.Name;
            this.Provider = pp.PPInvoice.Provider.Name;
            this.ExpenseAccount = pp.PPInvoice.AccountExpense.Position1+"-"+ pp.PPInvoice.AccountExpense.Position2 + "-"+ pp.PPInvoice.AccountExpense.Position3 + "-"+ pp.PPInvoice.AccountExpense.Position4 ;
            this.ExpenseAccount += " | " + pp.PPInvoice.AccountExpense.Description;
            this.BranchList = new List<string>(); 
            foreach (var b in pp.PPInvoice.PPInvoiceFile)
            {
                if (b.Name.ToUpper().Contains(".XML"))
                {
                    this.S_Xml = b.Name;
                }
                else if (b.Name.ToUpper().Contains(".PDF"))
                {
                    this.S_PDF = b.Name;
                }
                else
                {
                    this.S_Other = b.Name;
                }
            }
            foreach (var b in pp.PPInvoice.PPInvoiceBranch)
            {
                this.Branch += b.Branch.Name + " " + string.Format("{0:c2}", b.Expense_Amount) + "-";
                this.BranchList.Add(b.Branch.Name + " " + string.Format("{0:c2}", b.Expense_Amount));
            }
        }
    }
    public class BkTransaccionExpenses
    {
        public BkTransaccionExpenses() { }
        public int  Id { get; set; }
        public string ExpenseComment { get; set; }
        public decimal ExpenseAmount { get; set; }
        public int TypeInvoiceId { get; set; }
        public string TypeInvoice { get; set; }
        public string BranchJson { get; set; }
        public string Branch { get; set; }
        public string FileName { get; set; }
        public HttpPostedFileBase File { get; set; }
        public List<string> BranchList { get; set; }
         
        public BkTransaccionExpenses(Model.Bank_File expense) 
        {
            this.Id = expense.Id;
            this.ExpenseComment = expense.Comment;
            this.ExpenseAmount = expense.Amount.Value;
            this.TypeInvoiceId = expense.Cat_TypeInvoiceId_FK.Value;
            this.TypeInvoice = expense.TypeInvoiceProvider.Name;
            this.BranchList = new List<string>();
            this.FileName = expense.Name;
            foreach (var b in expense.BankTransactionBranch)
            {
                this.Branch += b.Branch.Name + " " + string.Format("{0:c2}", b.Expense_Amount)+"-";
                this.BranchList.Add(b.Branch.Name + " " + string.Format("{0:c2}", b.Expense_Amount));
            }
        }
    }
}