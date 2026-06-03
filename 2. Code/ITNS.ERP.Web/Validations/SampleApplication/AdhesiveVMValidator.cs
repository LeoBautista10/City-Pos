using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.SampleApplication;

namespace ITNS.ERP.Web.Validations.SampleApplication
{
    public class AdhesiveVMValidator : AbstractValidator<Sam_AdhesiveVM>
    {
        public AdhesiveVMValidator()
        {
            RuleFor(r => r.AdhesiveTypeId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.AdhesiveType).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.BatchOfAdhesive).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.BatchOfAdhesive).MaximumLength(120).WithMessage(Resource.MaxStringLength + " " + "120");

            RuleFor(r => r.ConsumedAmount).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.ConsumedAmount).GreaterThan(0).WithMessage(Resource.GreaterThanZero);
        }
    }
}