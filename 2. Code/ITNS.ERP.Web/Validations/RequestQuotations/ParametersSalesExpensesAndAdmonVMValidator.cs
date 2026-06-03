using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.RequestQuotations;

namespace ITNS.ERP.Web.Validations.RequestQuotations
{
    public class ParametersSalesExpensesAndAdmonVMValidator : AbstractValidator<RQ_ParametersSalesExpensesAndAdmonVM>
    {
        public ParametersSalesExpensesAndAdmonVMValidator()
        {
            RuleFor(r => r.SellingExpense).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.SellingExpense).GreaterThan(0).WithMessage(Resource.GreaterThanZero);

            RuleFor(r => r.AdmonExpense).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.AdmonExpense).GreaterThan(0).WithMessage(Resource.GreaterThanZero);

            RuleFor(r => r.OtherExpense).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.OtherExpense).GreaterThan(0).WithMessage(Resource.GreaterThanZero);

            RuleFor(r => r.FinancialExpense).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.FinancialExpense).GreaterThan(0).WithMessage(Resource.GreaterThanZero);

            RuleFor(r => r.DesiredProfit).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.DesiredProfit).GreaterThan(0).WithMessage(Resource.GreaterThanZero);

            RuleFor(r => r.FinancingRate).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.FinancingRate).GreaterThan(0).WithMessage(Resource.GreaterThanZero);
        }
    }
}