using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.RequestQuotations;

namespace ITNS.ERP.Web.Validations.RequestQuotations
{
    public class ProductionProcessVMValidator : AbstractValidator<RQ_ProductionProcessVM>
    {
        public ProductionProcessVMValidator()
        {
            RuleFor(r => r.Hours).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Hours).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");

            RuleFor(r => r.Order).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Order).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");
        }
    }
}