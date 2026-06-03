using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Finance
{
    public class MonexVM
    {
        public MonexVM()
        { 
            MonexSPEIVM = new List<MonexListVM>();
            MonexSPIDVM = new List<MonexListVM>();
            MonexTRANVM = new List<MonexListVM>();
        }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int? cmbBankId { get; set; }

        public List<MonexListVM> MonexSPEIVM  { get; set; }
        public List<MonexListVM> MonexSPIDVM { get; set; }
        public List<MonexListVM> MonexTRANVM { get; set; }
    }
    public class MonexListVM
    {
        public MonexListVM() { }

        public string Clabe { get; set; }
        public decimal Amount { get; set; }
        public string Email { get; set; }
        public string Concept { get; set; }
        public int Referent { get; set; }
        public string CodeOperation { get; set; }
        public MonexListVM(BankTransaction i, int type) 
        {
            Provider p = i.PPTransactionInvoice.FirstOrDefault().PPInvoice.Provider;

            switch (i.Bank.Cat_CurrencyId_FK)
            {
                case 1:
                    this.Clabe = p.AccountToPaid_MXN==null?"": p.AccountToPaid_MXN.Replace(",", "");
                    break;
                case 2:
                    this.Clabe = p.AccountToPaid_USD == null ? "" : p.AccountToPaid_USD.Replace(",", "");
                    break;
                case 3:
                    this.Clabe = p.AccountToPaid_EUR == null ? "" : p.AccountToPaid_EUR.Replace(",", "");
                    break;
            }

            if (type != 3)
                this.Clabe = this.Clabe.Length > 18 ? this.Clabe.Substring(0, 18) : this.Clabe;

            this.Amount = Convert.ToDecimal(string.Format("{0:F2}", i.Withdraw));
            this.Email = p.Email.Replace(",","");   
            this.Concept = i.Concept.Length > 30? i.Concept.Replace(",", "").Replace("\t", "").Substring(0, 30):i.Concept.Replace(",", "").Replace("\t", "");
             
            this.Referent = i.Folio;

            if (p.Cat_Account_Expense_Id_FK != null)
                this.CodeOperation = "04";
            else
                this.CodeOperation = "05";
        }
    }
}