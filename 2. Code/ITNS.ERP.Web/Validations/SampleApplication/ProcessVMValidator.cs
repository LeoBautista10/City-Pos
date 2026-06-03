using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.SampleApplication;

namespace ITNS.ERP.Web.Validations.SampleApplication
{
    public class ProcessVMValidator : AbstractValidator<Sam_ProcessVM>
    {
        public ProcessVMValidator()
        {
            RuleFor(r => r.TimeConsumed).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.TimeConsumed).GreaterThan(0).WithMessage(Resource.GreaterThanZero);

            RuleFor(r => r.Observation).MaximumLength(250).WithMessage(Resource.MaxStringLength + " " + "250");
        }
    }
}