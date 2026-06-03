using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class TypeRequestVMValidator : AbstractValidator<TypeRequestVM>
    {
        public TypeRequestVMValidator()
        {
            RuleFor(r => r.Code).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Code).MaximumLength(20).WithMessage(Resource.MaxStringLength + " " + "20");

            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Name).MaximumLength(120).WithMessage(Resource.MaxStringLength + " " + "120");

            RuleFor(r => r.Order).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.Active).NotEmpty().WithMessage(Resource.Required);
        }
    }
}