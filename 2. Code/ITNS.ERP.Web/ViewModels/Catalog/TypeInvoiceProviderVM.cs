using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web; 

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class TypeInvoiceProviderVM  
    {

        public int? Id { get; set; }

        public string Code { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public bool NoExpense { get; set; }
        public bool NoEDR { get; set; }
        public int? Cat_AccountExpense_Id { get; set; }
        public string AccountExpense { get; set; }
        public int? ExpenseGroupId { get; set; }
        public string ExpenseGroup { get; set; }

        public TypeInvoiceProviderVM(TypeInvoiceProvider TF)
        {
            this.Id = TF.Id;
            this.Code = TF.Code;
            this.Name = TF.Name;
            this.NoExpense = TF.NoExpense;
            this.NoEDR = TF.NoEDR;
            this.Cat_AccountExpense_Id = TF.Cat_AccountExpense_Id_FK; 
            this.Active = TF.Active;
            if (TF.AccountExpense != null)
            {
                this.AccountExpense = string.Format("{0}-{1}-{2}-{3} | {4}", TF.AccountExpense.Position1,
                    TF.AccountExpense.Position2,
                    TF.AccountExpense.Position3,
                    TF.AccountExpense.Position4,
                    TF.AccountExpense.Description);
            }
            this.ExpenseGroupId = TF.Cat_ExpenseGroupId_FK;
            this.ExpenseGroup = string.Format("{0} | {1}", TF.ExpenseGroup?.Code, TF.ExpenseGroup?.Name);
        }
        public TypeInvoiceProviderVM()
        {

        } 
         
    }
}