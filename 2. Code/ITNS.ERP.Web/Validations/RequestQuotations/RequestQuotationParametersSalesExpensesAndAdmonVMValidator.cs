using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.RequestQuotations;

namespace ITNS.ERP.Web.Validations.RequestQuotations
{
    public class RequestQuotationParametersSalesExpensesAndAdmonVMValidator : AbstractValidator<RequestQuotationParametersSalesExpensesAndAdmonVM>
    {
        public RequestQuotationParametersSalesExpensesAndAdmonVMValidator()
        {
            //RuleFor(r => r.SellingExpense).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.SellingExpense)
            .NotEmpty().WithMessage(Resource.Required)
            .GreaterThan(0).WithMessage(Resource.Required);

            RuleFor(r => r.AdmonExpenses)
          .NotEmpty().WithMessage(Resource.Required)
          .GreaterThan(0).WithMessage(Resource.Required);

            RuleFor(r => r.OtherExpenses)
          .NotEmpty().WithMessage(Resource.Required)
          .GreaterThan(0).WithMessage(Resource.Required);

            RuleFor(r => r.FinancialExpenses)
          .NotEmpty().WithMessage(Resource.Required)
          .GreaterThan(0).WithMessage(Resource.Required);

            RuleFor(r => r.DesiredProfit)
          .NotEmpty().WithMessage(Resource.Required)
          .GreaterThan(0).WithMessage(Resource.Required);


            RuleFor(r => r.FinancingRate)
         .NotEmpty().WithMessage(Resource.Required)
         .GreaterThan(0).WithMessage(Resource.Required);
        }
    }
}