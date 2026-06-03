using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.RequestQuotations;

namespace ITNS.ERP.Web.Validations.RequestQuotations
{
    public class PlanningVMValidator : AbstractValidator<RQ_PlanningVM>
    {
        public PlanningVMValidator()
        {
            RuleFor(r => r.SamplesTE).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.SamplesTE).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");

            RuleFor(r => r.ProductionTE).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.ProductionTE).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");

            RuleFor(r => r.PlanningObservation).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PlanningObservation).MaximumLength(250).WithMessage(Resource.MaxStringLength + "250");

            RuleFor(r => r.RQ_PlanningMaterialList).NotNull().WithMessage(Resource.AddAtLeastOneArticle).OverridePropertyName("PlanningMaterial");
            RuleForEach(c => c.RQ_PlanningMaterialList).SetValidator(new PlanningMaterialVMValidator());
        }
    }
}