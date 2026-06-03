using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Warehouses.MassTransfers;

namespace ITNS.ERP.Web.Validations.Warehouses.MassTransfers
{
    public class MassTransferItemVMValidator : AbstractValidator<MassTransferItemVM>
    {
        public MassTransferItemVMValidator()
        {
            RuleFor(r => r.Quantity).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.Quantity).GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");

            When(m => m.StatusId == 3, () => {
                RuleFor(r => r.Action).NotNull().WithMessage(Resource.Required);

                When(m => m.Action == false, () => {
                    RuleFor(r => r.ReasonId).NotEmpty().WithMessage(Resource.Required);
                });
            });

            RuleFor(r => r.Comments).MaximumLength(300).WithMessage(Resource.MaxStringLength + " 300");
        }
    }
}