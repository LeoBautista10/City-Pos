using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Purchases.PurchaseOrders;

namespace ITNS.ERP.Web.Validations.Purchases.PurchaseOrders
{
    public class PurchaseOrderItemVMValidator : AbstractValidator<PurchaseOrderItemVM>
    {
        public PurchaseOrderItemVMValidator()
        {
            RuleFor(r => r.Quantity).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Quantity).GreaterThan(0).WithMessage(Resource.GreaterThanZero);

            RuleFor(r => r.UnitCost).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.UnitCost).GreaterThan(0).WithMessage(Resource.GreaterThanZero);

            RuleFor(r => r.SubTotal).NotEmpty().WithMessage(Resource.Required);
        }
    }
}