using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Purchases.Quotations;

namespace ITNS.ERP.Web.Validations.Purchases.Quotations
{
    public class DirectQuotationItemVMValidator : AbstractValidator<DirectQuotationItemVM>
    {
        public DirectQuotationItemVMValidator()
        {
            When(m => m.Selected == true, () => {
                //RuleFor(r => r.RequisitionQuantity).NotEmpty().WithMessage(Resource.Required).OverridePropertyName("");

                RuleFor(r => r.Quantity).NotEmpty().WithMessage(Resource.Quantity + " " + Resource.Required).OverridePropertyName("");
                RuleFor(r => r.Quantity).GreaterThan(0).WithMessage(Resource.Quantity + " " + Resource.GreaterThan + " 0").OverridePropertyName("");

                RuleFor(r => r.UnitCost).NotEmpty().WithMessage(Resource.UnitCost + " " + Resource.Required).OverridePropertyName("");
                RuleFor(r => r.UnitCost).GreaterThan(0).WithMessage(Resource.Quantity + " " + Resource.GreaterThan + " 0").OverridePropertyName("");

                RuleFor(r => r.Quantity).LessThanOrEqualTo(r => r.RequisitionQuantity).WithMessage(Resource.DirectQuotationError3).OverridePropertyName("");
            });
        }
    }
}