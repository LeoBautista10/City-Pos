using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.SampleApplication;

namespace ITNS.ERP.Web.Validations.SampleApplication
{
    public class EngineerProcessVMValidator : AbstractValidator<Sam_EngineerProcessVM>
    {
        public EngineerProcessVMValidator()
        {
            RuleFor(r => r.Order).GreaterThan(0).WithMessage(Resource.GreaterThanZero);
        }
    }
}