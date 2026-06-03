using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.RequestQuotations;

namespace ITNS.ERP.Web.Validations.RequestQuotations
{
    public class LogVMValidator : AbstractValidator<LogVM>
    {
        public LogVMValidator()
        {
            RuleFor(r => r.Observation).MaximumLength(250).WithMessage(Resource.MaxStringLength + "250");
        }
    }
}