using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.SampleApplication;

namespace ITNS.ERP.Web.Validations.SampleApplication
{
    public class MaterialVMValidator : AbstractValidator<Sam_MaterialVM>
    {
        public MaterialVMValidator()
        {
            RuleFor(r => r.MaterialId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Material).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.BatchOfMaterial).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.BatchOfMaterial).MaximumLength(120).WithMessage(Resource.MaxStringLength + " " + "120");

            RuleFor(r => r.ConsumedAmount).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.ConsumedAmount).GreaterThan(0).WithMessage(Resource.GreaterThanZero);

            RuleFor(r => r.Observation).MaximumLength(250).WithMessage(Resource.MaxStringLength + " " + "250");
        }
    }
}