using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class DivisionVMValidator : AbstractValidator<DivisionVM>
    {
        public DivisionVMValidator()
        {
            RuleFor(r => r.Code).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Code).MaximumLength(120).WithMessage(Resource.MaxStringLength + "10");
            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Name).MaximumLength(120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.Description).MaximumLength(300).WithMessage(Resource.MaxStringLength + "300");
        }
    }
}