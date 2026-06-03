using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Admin;

namespace ITNS.ERP.Web.Validations.Admin
{
    public class ParameterVMValidator : AbstractValidator<ParameterVM>
    {
        public ParameterVMValidator()
        {
            RuleFor(r => r.Category).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Category).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Name).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.Description).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Description).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");

            RuleFor(r => r.Value).NotEmpty().WithMessage(Resource.Required);
        }
    }
}