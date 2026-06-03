using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.RequestQuotations;

namespace ITNS.ERP.Web.Validations.RequestQuotations
{
    public class QuoterVMValidator : AbstractValidator<RQ_QuoterVM>
    {
        public QuoterVMValidator()
        {
            RuleFor(r => r.TotalMaterialCost).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");
            RuleFor(r => r.TotalCostMachine).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");
            RuleFor(r => r.TotalCostMan).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");
            RuleFor(r => r.TotalCostProcess).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");

            //Sale&Admon
            RuleFor(r => r.TotalCostProduction).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");
            RuleFor(r => r.SellingExpense).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");
            RuleFor(r => r.SellingExpensePercentage).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");
            RuleFor(r => r.AdmonExpenses).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");
            RuleFor(r => r.AdmonExpensesPercentage).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");
            RuleFor(r => r.OtherExpenses).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");
            RuleFor(r => r.OtherExpensesPercentage).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");
            RuleFor(r => r.FinancialExpenses).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");
            RuleFor(r => r.FinancialExpensesPercentage).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");
            RuleFor(r => r.TotalExpensesSalesAdmon).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");
            RuleFor(r => r.TotalCost).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");

            //Financing&Utility
            RuleFor(r => r.QtyMonthly).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");
            RuleFor(r => r.TotalUnitCost).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");

            RuleFor(r => r.CreditDays).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.CreditDays).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");

            RuleFor(r => r.CostFinancing).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.CostFinancing).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");

            RuleFor(r => r.DesiredProfit).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.DesiredProfit).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");

            RuleFor(r => r.MonthlyValueProject).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.MonthlyValueProject).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");

            RuleFor(r => r.MonthlyProfitProject).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.MonthlyProfitProject).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");

            RuleFor(r => r.UnitSellingPrice).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.UnitSellingPrice).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");

            RuleFor(r => r.FinancingRate).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.FinancingRate).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");

            RuleFor(r => r.Max).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Max).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");

            RuleFor(r => r.Min).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Min).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");

            RuleFor(r => r.Date).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.Materials).NotNull().WithMessage(Resource.AtLeastOneMaterial).OverridePropertyName("Materials");
            RuleForEach(c => c.Materials).SetValidator(new QuoterMaterialVMValidator());

            RuleFor(r => r.Processes).NotNull().WithMessage(Resource.AtLeastOneProcess).OverridePropertyName("Process");
            RuleForEach(c => c.Processes).SetValidator(new QuoterProcessVMValidator());
        }
    }
}