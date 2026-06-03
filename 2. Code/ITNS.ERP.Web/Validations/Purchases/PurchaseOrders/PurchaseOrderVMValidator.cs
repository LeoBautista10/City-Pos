using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Purchases.PurchaseOrders;

namespace ITNS.ERP.Web.Validations.Purchases.PurchaseOrders
{
    public class PurchaseOrderVMValidator : AbstractValidator<PurchaseOrderVM>
    {
        public PurchaseOrderVMValidator()
        {
            RuleFor(r => r.OpenPurchaseOrder).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.PaymentTermsId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.WarehouseId).NotEmpty().WithMessage(Resource.Required);

            When(m => m.Foreign, () => {
                RuleFor(r => r.ImportType).NotEmpty().WithMessage(Resource.Required);

                RuleFor(r => r.IntegratedCost).NotEmpty().WithMessage(Resource.Required);

                RuleFor(r => r.CustomAgentId).NotEmpty().WithMessage(Resource.Required);
            });

            RuleForEach(c => c.Item).SetValidator(new PurchaseOrderItemVMValidator());
        }
    }
}