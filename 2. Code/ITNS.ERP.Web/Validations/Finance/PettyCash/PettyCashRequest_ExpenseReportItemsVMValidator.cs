using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Finance;

namespace ITNS.ERP.Web.Validations.Finance.PettyCash
{
    public class PettyCashRequest_ExpenseReportItemsVMValidator:AbstractValidator<PettyCashRequest_ExpenseReportItemsVM>
    {
        public PettyCashRequest_ExpenseReportItemsVMValidator()
        {
            RuleFor(r => r.VoucherDate).NotEmpty().WithMessage(Resource.Required);
            //RuleFor(r => r.FileV).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.Description).MaximumLength(250).WithMessage(Resource.MaxStringLength + "250");
            RuleFor(r => r.Cat_ExpenseTypeId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Amount).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Amount).GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");
        }
    }
}