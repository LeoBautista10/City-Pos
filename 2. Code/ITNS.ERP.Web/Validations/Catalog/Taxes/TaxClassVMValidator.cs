using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog.Taxes;

namespace ITNS.ERP.Web.Validations.Catalog.Taxes
{
    public class TaxClassVMValidator : AbstractValidator<TaxClassVM>
    {
        public TaxClassVMValidator()
        {
            RuleFor(r => r.Code).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Code).MaximumLength(20).WithMessage(Resource.MaxStringLength + "20");

            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Name).MaximumLength(120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.Description).MaximumLength(300).WithMessage(Resource.MaxStringLength + "300");

            RuleFor(r => r.Active).NotEmpty().WithMessage(Resource.Required);
        }
    }
}