using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels;
using ITNS.ERP.Web.ViewModels.Finance.CancellationInvoice;

namespace ITNS.ERP.Web.Validations
{
    public class TechnicalVMValidator : AbstractValidator<TechnicalVM>
    {
        public TechnicalVMValidator()
        {
            RuleFor(r => r.userId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.ServiceOfficeId).NotEmpty().WithMessage(Resource.Required);
        }
    }
}