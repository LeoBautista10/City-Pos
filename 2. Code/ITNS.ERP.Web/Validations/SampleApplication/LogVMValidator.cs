using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.SampleApplication;

namespace ITNS.ERP.Web.Validations.SampleApplication
{
    public class LogVMValidator : AbstractValidator<Sam_LogVM>
    {
        public LogVMValidator()
        {
            RuleFor(r => r.Observation).MaximumLength(250).WithMessage(Resource.MaxStringLength + " " + "250");
        }
    }
}