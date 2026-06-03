using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.SampleApplication;

namespace ITNS.ERP.Web.Validations.SampleApplication
{
    public class PlanningVMValidator : AbstractValidator<Sam_PlanningVM>
    {
        public PlanningVMValidator()
        {
            RuleFor(r => r.MaterialId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.InStock).NotEmpty().WithMessage(Resource.Required);
        }
    }
}