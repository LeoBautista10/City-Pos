using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.RequestQuotations;

namespace ITNS.ERP.Web.Validations.RequestQuotations
{
    public class PlanningMaterialVMValidator : AbstractValidator<RQ_PlanningMaterialVM>
    {
        public PlanningMaterialVMValidator()
        {
            RuleFor(r => r.CalculationOfMaterial).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.CalculationOfMaterial).GreaterThan(1).WithMessage(Resource.GreaterThan + "1");
        }
    }
}