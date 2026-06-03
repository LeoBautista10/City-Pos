using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class GeneralAccountVMValidator : AbstractValidator<GeneralAccountVM>
    {
        public GeneralAccountVMValidator()
        {
            RuleFor(r => r.AccountId).NotEmpty().WithMessage(Resource.Required);
        }
    }
}