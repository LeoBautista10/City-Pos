using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Vales;

namespace ITNS.ERP.Web.Validations.Vales
{
    public class ValesVMValidator : AbstractValidator<ValesVM>
    {
        public ValesVMValidator()
        {



            When(r => r.AppliesTo == Model.System.enums.Vale.ValeApplyTo.PurchaseOrder, () => {
                RuleFor(r => r.Cat_ProviderId).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.PO_PurchaseOrderId).NotEmpty().WithMessage(Resource.Required);
            });

            When(r => r.AppliesTo == Model.System.enums.Vale.ValeApplyTo.SaleOrder, () => {
                RuleFor(r => r.CustomerId).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.PIC_PickingListId).NotEmpty().WithMessage(Resource.Required);
            });

            RuleFor(r => r.Ammount).NotEmpty().WithMessage(Resource.Required)
                                   .GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");

            RuleFor(r => r.Comments)
                .NotNull().WithMessage(Resource.Required)
                .MaximumLength(300).WithMessage(Resource.MaxStringLength + " 300");


            RuleFor(r => r.ClassificationVale_Id).NotNull().WithMessage(Resource.Required);



        }
    }
}