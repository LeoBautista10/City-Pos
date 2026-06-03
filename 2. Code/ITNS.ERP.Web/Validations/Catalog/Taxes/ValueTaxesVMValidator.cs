using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog.Taxes;

namespace ITNS.ERP.Web.Validations.Catalog.Taxes
{
    public class ValueTaxesVMValidator : AbstractValidator<ValueTaxesVM>
    {
        public ValueTaxesVMValidator()
        {
            RuleFor(r => r.Active).NotEmpty().WithMessage(Resource.Required); 
            RuleFor(r => r.Value).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Value).GreaterThanOrEqualTo(0).WithMessage(Resource.GreaterThanOrEqualTo+" 0");

            RuleFor(r => r.Label).MaximumLength(120).WithMessage(Resource.MaxStringLength + " 120");

            When(r => r.Iva == true, () => {
                RuleFor(r => r.IvaValue).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.IvaValue).GreaterThanOrEqualTo(0).WithMessage(Resource.GreaterThanOrEqualTo + " 0");
            });

        }
    }
}