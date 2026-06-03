using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.SampleApplication;

namespace ITNS.ERP.Web.Validations.SampleApplication
{
    public class OpeningSampleApplicationVMValidator : AbstractValidator<OpeningSampleApplicationVM>
    {
        public OpeningSampleApplicationVMValidator()
        {
            RuleFor(r => r.DateApplication).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.DateRequired).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.TypeRequestId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Tooling).NotEmpty().WithMessage(Resource.Required);
        }
    }
}