using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.ProviderP
{
    public class PPInvoiceBranchVM
    {
        public int PP_InvoiceId { get; set; }
        public string BranchOffice { get; set; }
        public int BranchOfficeId { get; set; }
        public decimal Expenses { get; set; }

        public PPInvoiceBranchVM() { }


        public PPInvoiceBranchVM(PPInvoiceBranch vm) 
        {
            this.PP_InvoiceId = vm.PP_InvoiceId_FK;
            this.BranchOffice = vm.Branch.Name;
            this.BranchOfficeId = vm.War_WarehouseId_FK;
            this.Expenses = vm.Expense_Amount;
        }


    }
}