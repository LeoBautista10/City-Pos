using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Finance;


namespace ITNS.ERP.Web.Validations.Finance.PettyCash
{
    public class PettyCashRequest_ExpenseReportFoliosVMValidator: AbstractValidator<PettyCashRequest_ExpenseReportFoliosVM>
    {
        public PettyCashRequest_ExpenseReportFoliosVMValidator()
        {
            RuleFor(r => r.PettyCashResquestId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.AllocationPercentage).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.AllocationPercentage).GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");

            RuleFor(r => r.Amount).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Amount).GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");
        }
    }
}