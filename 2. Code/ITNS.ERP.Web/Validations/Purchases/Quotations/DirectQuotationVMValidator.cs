using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Purchases.Quotations;
using System.Linq;

namespace ITNS.ERP.Web.Validations.Purchases.Quotations
{
    public class DirectQuotationVMValidator : AbstractValidator<DirectQuotationVM>
    {
        public DirectQuotationVMValidator()
        {
            RuleFor(r => r.ProviderId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.GroupId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.CurrencyId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.Item).Must(r => r != null).WithMessage(Resource.DirectQuotationError1).OverridePropertyName("");

            //When(m => m.Item != null, () =>
            //{
            //    RuleFor(r => r.Item).Must(r => r.Any(c => c.Selected)).WithMessage(Resource.DirectQuotationError2).OverridePropertyName("");

            //    //RuleFor(r => r.Item).Must(r => r.Any(c => c.Selected && c.UnitCost > 0)).WithMessage(Resource.UnitCost + " " + Resource.GreaterThan + " 0").OverridePropertyName("");
            //    //RuleFor(r => r.Item).Must(r => r.Any(c => c.Selected && c.Quantity > 0)).WithMessage(Resource.Quantity + " " + Resource.GreaterThan + " 0").OverridePropertyName("");
            //    ////RuleFor(r => r.Item).Must(r => r.Any(c => c.Selected && c.Quantity > c.RequisitionQuantity)).WithMessage(Resource.DirectQuotationError3).OverridePropertyName("");

            //    ////RuleFor(r => r.Item).Must(UnitCost_GreaterThan_0).WithMessage(Resource.UnitCost + " " + Resource.GreaterThan + " 0").OverridePropertyName("");
            //});

            RuleForEach(c => c.Item).SetValidator(new DirectQuotationItemVMValidator());
        }

        //private bool UnitCost_GreaterThan_0(IEnumerable<DirectQuotationItemVM> Items)
        //{
        //    if (Items.Any(a => a.Selected == true && a.UnitCost <= 0))
        //        return true;
        //    else
        //        return false;
        //}
    }
}