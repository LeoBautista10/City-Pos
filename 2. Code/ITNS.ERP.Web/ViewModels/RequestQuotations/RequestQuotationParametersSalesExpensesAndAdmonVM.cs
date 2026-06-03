using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.RequestQuotations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.RequestQuotations
{
    public class RequestQuotationParametersSalesExpensesAndAdmonVM : IValidatableObject
    {
        public RequestQuotationParametersSalesExpensesAndAdmonVM() { }

        public int Id { get; set; }
        public decimal SellingExpense { get; set; }
        public decimal AdmonExpenses { get; set; }
        public decimal OtherExpenses { get; set; }
        public decimal FinancialExpenses { get; set; }
        public decimal DesiredProfit { get; set; }
        public decimal FinancingRate { get; set; }
        public DateTime? ModificationDate { get; set; }
        public string ModifiedBy { get; set; }


        public RequestQuotationParametersSalesExpensesAndAdmonVM(RequestQuotationParametersSalesExpensesAndAdmon rq)
        {
            this.Id = rq.Id;
            this.SellingExpense = rq.SellingExpense;
            this.AdmonExpenses = rq.AdmonExpenses;
            this.OtherExpenses = rq.OtherExpenses;
            this.FinancialExpenses = rq.FinancialExpenses;
            this.DesiredProfit = rq.DesiredProfit;
            this.FinancingRate = rq.FinancingRate;
        



            if (rq.RQ_User_Modified != null)
            {
                this.ModifiedBy = rq.RQ_User_Modified.FullName;
                this.ModificationDate = rq.Modified_Date.Value;
            }
            else
            {
                this.ModifiedBy = rq.RQ_User_Create.FullName;
                this.ModificationDate = rq.Created_Date;
            }
        }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new RequestQuotationParametersSalesExpensesAndAdmonVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}