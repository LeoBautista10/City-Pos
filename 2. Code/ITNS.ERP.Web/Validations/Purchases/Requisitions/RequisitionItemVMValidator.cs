using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Purchases.Requisitions;

namespace ITNS.ERP.Web.Validations.Purchases.Requisitions
{
    public class RequisitionItemVMValidator : AbstractValidator<RequisitionItemVM>
    {
        public RequisitionItemVMValidator()
        {
            RuleFor(r => r.Quantity).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.Observations).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");

            //When(m => m.Manual, () => {
                RuleFor(r => r.UnitOfMeasureId).NotEmpty().WithMessage(Resource.Required);
            //});

            When(a => a.CostCenterActive, () => {
                RuleFor(a => a.CostCenterId).NotNull().WithMessage(Resource.Required);
            });
        }

        
    }
}