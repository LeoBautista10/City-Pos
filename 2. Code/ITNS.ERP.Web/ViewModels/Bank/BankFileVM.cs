using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Bank;
using ITNS.ERP.Web.Validations.Catalog;
using ITNS.ERP.Web.ViewModels.Sync;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.ViewModels.Bank
{
    public class BankFileVM
    {
        public BankFileVM() { }
        public int Id { get; set; }
        public string Comment { get; set; }
        public string Name { get; set; }
        public string URL { get; set; }
        public string TypeInvoice { get; set; }
        public bool PDF { get; set; }
        public bool IMAGEN { get; set; }
        public decimal? Ammount { get; set; }
        public decimal? IVA { get; set; }
        public List<SelectListItem> BranchList { get; set; }
        public BankFileVM(Bank_File LF)
        {
            this.Id = LF.Id;
            this.Comment = LF.Comment;
            this.Ammount = LF.Amount;
            this.IVA = LF.IVA;
            this.Name = LF.Name;
            this.IMAGEN = Name == "" ? false : (Name.ToLower().Contains(".jpeg") || Name.ToLower().Contains(".jpg") || Name.ToLower().Contains(".png")) ? true : false;
            this.PDF = Name == "" ? false : Name.ToLower().Contains(".pdf") ? true : false;
            this.URL = "~/Files/" + LF.BankTransaction.Bank.Cat_CompanyId_FK + "/" + "BK" + "/" + LF.BankTransaction.Bank.Id + "/"+ LF.BankTransaction.Folio + "/" + LF.Name;
            this.TypeInvoice = LF.TypeInvoiceProvider?.Name;
            this.BranchList = new List<SelectListItem>();
            if (LF.BankTransactionBranch.Count != 0)
            {
                this.BranchList = LF.BankTransactionBranch.Select(s => new SelectListItem
                {
                    Text = string.Format("{0} | {1} {2}", s.Branch.Code, s.Branch.Name, string.Format("{0:c0}", s.Expense_Amount)),
                    Value = s.Branch.Id + ""
                }).ToList();

            }
        }
    }
}