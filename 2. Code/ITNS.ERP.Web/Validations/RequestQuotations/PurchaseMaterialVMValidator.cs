using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.RequestQuotations;

namespace ITNS.ERP.Web.Validations.RequestQuotations
{
    public class PurchaseMaterialVMValidator : AbstractValidator<RQ_PurchaseMaterialVM>
    {
        public PurchaseMaterialVMValidator()
        {
            RuleFor(r => r.MaterialCode).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.AssignedProvider).NotEmpty().WithMessage(Resource.Required);
        }
    }
}