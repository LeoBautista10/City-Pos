using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.RequestQuotations;

namespace ITNS.ERP.Web.Validations.RequestQuotations
{
    public class PurchaseVMValidator : AbstractValidator<RQ_PurchaseVM>
    {
        public PurchaseVMValidator()
        {
            RuleFor(r => r.PurchaseObservation).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PurchaseObservation).MaximumLength(250).WithMessage(Resource.MaxStringLength + "250");
        }
    }
}