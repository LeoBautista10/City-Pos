using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Finance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.ProviderP
{
    public class NewPPInvoicesVM
    {
        public NewPPInvoicesVM() { }
        public int Complement { get; set; }
        public bool Third_Parties { get; set; }
        public int PPInvoiceID { get; set; }
        public int ProviderId { get; set; } 
        public string Comment { get; set; }
        public List<int> poId { get; set; }
        public List<CXPVM> Invoices { get; set; }
        public HttpPostedFileBase xml { get; set; }
    }


    public class BrachExpensesVM
    {
        public BrachExpensesVM() { }
        public int BranchOfficeId { get; set; }
        public string BranchOffice { get; set; }
        public string ExpensesName { get; set; }
        public int ExpensesId { get; set; }
        public string Branch { get; set; }
        public decimal Expenses { get; set; }
        public BrachExpensesVM(BankTransactionBranch bb) 
        {
            this.BranchOfficeId = bb.War_WarehouseId_FK;
            this.BranchOffice = bb.Branch.Code + " | " + bb.Branch.Name;
            this.Expenses = bb.Expense_Amount;
        }

        public BrachExpensesVM(PPInvoiceBranch bb)
        {
            this.BranchOfficeId = bb.War_WarehouseId_FK;
            this.BranchOffice = bb.Branch.Code + " | " + bb.Branch.Name;
            this.Expenses = bb.Expense_Amount;
        }
    }


    public class CostCenterVM
    {
        public CostCenterVM() { }
        public string Origen { get; set; }
        public int? UserId { get; set; }
        public string User { get; set; }
        public int CostCenterId { get; set; }
        public string CostCenter { get; set; }
        public string Department { get; set; }
        public decimal Expenses { get; set; }
        public string Comments { get; set; }
        public string Account { get; set; }
        public string AccountName { get; set; }
        public int IdCuentaContable { get; set; }

        public string FolioPol { get; set; }
        public string Date { get; set; }
        public string DateCreate { get; set; }
        public string UserCreate { get; set; }
        public string DepartmentCode { get; set; }
        public string Provider { get; set; }
        public string InvFolio { get; set; }
        public string AccountNameFather { get; set; }

        public CostCenterVM(Kpi_CenterCostExp e)
        {
            this.Origen = e.PPInvoice != null ? Resource.Invoice : e.BankTransaction != null ? Resource.Bank : Resource.Manual;
            this.FolioPol = e.PolicyFolio;
            this.CostCenter = e.CenterCost;
            this.DepartmentCode = e.Department.Code;
            this.Department = e.Department.Name;
            this.User = e.User == null ? "" : e.User.FullName;
            this.Account = e.Account.Position1 + "-" + e.Account.Position2 + "-" + e.Account.Position3 + "-" + e.Account.Position4;

            this.AccountName = e.Account.Description;
            this.Comments = e.Comment;
            this.Expenses = e.Total;
            this.Date = e.Date.ToShortDateString();
            this.DateCreate = e.Created_Date.ToShortDateString();
            this.UserCreate = e.UserCreate.FullName;
            this.Provider = e.PPInvoice?.Provider.Name;
            this.InvFolio = e.PPInvoice?.InvoiceFolio;
            this.AccountNameFather = e.Account.AccountGroup?.Name;
        }

    }
}