using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Purchases.Requisitions;

namespace ITNS.ERP.Web.Validations.Purchases.Requisitions
{
    public class RequisitionFileVMValidator : AbstractValidator<RequisitionFileVM>
    {
        public RequisitionFileVMValidator()
        {
            RuleFor(r => r.Name).MaximumLength(60).WithMessage(Resource.MaxStringLength + "60");
        }
    }
}