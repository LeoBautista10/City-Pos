using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.RequestQuotations;

namespace ITNS.ERP.Web.Validations.RequestQuotations
{
    public class EngineerVMValidator : AbstractValidator<RQ_EngineerVM>
    {
        public EngineerVMValidator()
        {
            RuleFor(r => r.TypeMaterial).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.TechnicalSpecification).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.Cost).NotEmpty().WithMessage(Resource.Required);
        }
    }
}