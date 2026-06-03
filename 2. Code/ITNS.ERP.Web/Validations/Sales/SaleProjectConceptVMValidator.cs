using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Sales;

namespace ITNS.ERP.Web.Validations.Sales
{
    public class SaleProjectConceptVMValidator : AbstractValidator<SaleProjectConceptVM>
    {
        public SaleProjectConceptVMValidator()
        {
            RuleFor(r => r.Index).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Name).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.Description).Length(0, 600).WithMessage(Resource.MaxStringLength + "600");
        }
    }
}