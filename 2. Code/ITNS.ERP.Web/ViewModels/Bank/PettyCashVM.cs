using ITNS.ERP.Model.System.enums.Bank;
using ITNS.ERP.Model.System.enums.Finance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Bank
{
    public class PettyCashVM
    {
        public int? PettyCashManagerId { get; set; }
        public string PettyCashManager { get; set; }
        public decimal? CreditLimit { get; set; }

        public decimal? Responsability { get; set; }
        public decimal? CashBalance { get; set; }
        public decimal? BalanceInDocuments { get; set; }
        public decimal? BalanceInTechnicians { get; set; }
        public decimal? BalanceCash { get; set; }
        public bool AnyMovement { get; set; } = false;
        public int PendingTransactions { get; set; } = 0;
        public decimal PendingDeposit { get; set; }

        public PettyCashVM(Model.PettyCash pc)
        {
            this.CreditLimit = pc.CreditLimit;
            this.PettyCashManagerId = pc.PettyCashManagerId_FK;
            this.PettyCashManager = pc.User.FullName;
            
            this.PendingTransactions = pc.Bank.BankTransaction.Where(a => a.Status == StatusTransaction.Created).Count();



            this.BalanceInTechnicians = pc.Bank.PettyCashRequests.Where(a =>
                                                                            a.RequestsStatus == PettyCashRequestsStatus.Approved ||
                                                                            a.RequestsStatus == PettyCashRequestsStatus.PartialChecked
                                                                        )
                                                                        .ToList().Sum(a => a.AmountRequest - a.PettyCashRequest_ExpenseReport
                                                                        .Where(b => b.Status == PettyCashRequestExpense_Status.Authorized)
                                                                        .ToList().Sum(c => c.TotalExpenseReport));

            this.BalanceInDocuments = pc.Bank.PettyCashRequests.Where(a =>!a.PettyCashRequest_MgrExpenseReportItems.Any(b=>b.PettyCashRequest_MgrExpenseReport.Status==PettyCashRequestExpense_Status.Authorized)  && 
                                                                        (a.RequestsStatus == PettyCashRequestsStatus.PartialChecked ||
                                                                         a.RequestsStatus == PettyCashRequestsStatus.Checked)
                                                                       )
                                                                       .ToList().Sum(b => b.PettyCashRequest_ExpenseReport
                                                                       .Where(a => a.Status == PettyCashRequestExpense_Status.Authorized && !a.ReturnCash)
                                                                       .Sum(a => a.TotalExpenseReport));


            this.BalanceCash = pc.Bank.PettyCashRequests.Where(a => !a.PettyCashRequest_MgrExpenseReportItems.Any(b => b.PettyCashRequest_MgrExpenseReport.Status == PettyCashRequestExpense_Status.Authorized) &&
                                                                        (a.RequestsStatus == PettyCashRequestsStatus.PartialChecked ||
                                                                         a.RequestsStatus == PettyCashRequestsStatus.Checked)
                                                                       )
                                                                       .ToList().Sum(b => b.PettyCashRequest_ExpenseReport
                                                                       .Where(a => a.Status == PettyCashRequestExpense_Status.Authorized && a.ReturnCash)
                                                                       .Sum(a => a.TotalExpenseReport));

            this.PendingDeposit = pc.Bank.PettyCashRequest_MgrExpenseReport.Where(a => a.Status == PettyCashRequestExpense_Status.Authorized && 
                                                                                       a.ReplenishmentMoney && 
                                                                                       a.ReplenishmentCompleted != true)
                                                                            .Sum(a => a.Amount);

            if (pc.Bank.Company.CompanySystemAlteration.Branch)
            {
                this.PendingDeposit = pc.Bank.BankTransaction.Where(w => w.StatusEX == StatusTransaction.Authorized).Sum(s => s.Withdraw);


                this.Responsability =  pc.Bank.BankTransaction.Where(a => a.StatusEX != StatusTransaction.Rejected)
                                                                                .Sum(a => a.Deposit - a.Withdraw);
            }

            this.AnyMovement = (pc.Bank.Balance > 0 || this.Responsability > 0 || this.CashBalance > 0 || this.BalanceInDocuments > 0 || this.BalanceInTechnicians > 0);

        }


        public PettyCashVM(Model.PettyCash pc, bool index)
        {
            this.CreditLimit = pc.CreditLimit;
            this.PettyCashManagerId = pc.PettyCashManagerId_FK;
            this.PettyCashManager = pc.User.FullName;

            this.PendingTransactions = pc.Bank.BankTransaction.Where(a => a.Status == StatusTransaction.Created).Count(); 

            this.PendingDeposit = pc.Bank.PettyCashRequest_MgrExpenseReport.Where(a => a.Status == PettyCashRequestExpense_Status.Authorized &&
                                                                                       a.ReplenishmentMoney &&
                                                                                       a.ReplenishmentCompleted != true)
                                                                            .Sum(a => a.Amount);

            if (pc.Bank.Company.CompanySystemAlteration.Branch)
            {
                this.PendingDeposit = pc.Bank.BankTransaction.Where(w => w.StatusEX == StatusTransaction.Authorized).Sum(s => s.Withdraw);


                this.Responsability = pc.Bank.BankTransaction.Where(a => a.StatusEX != StatusTransaction.Rejected)
                                                                                .Sum(a => a.Deposit - a.Withdraw);
            }

            this.AnyMovement = (pc.Bank.Balance > 0 || this.Responsability > 0 || this.CashBalance > 0 || this.BalanceInDocuments > 0 || this.BalanceInTechnicians > 0);

        }
        public PettyCashVM()
        {
            this.Responsability = 0;
            this.CashBalance = 0;
            this.BalanceInDocuments = 0;
            this.BalanceInTechnicians = 0;
            this.PendingTransactions = 0;
        }
    }
}