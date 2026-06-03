using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Warehouses.MassTransfers;

namespace ITNS.ERP.Web.Validations.Warehouses.MassTransfers
{
    public class MassTransferVMValidator : AbstractValidator<MassTransferVM>
    {
        public MassTransferVMValidator()
        {
            RuleFor(r => r.Warehouse_Start_Id).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.Warehouse_End_Id).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.Item).Must(r => r != null).WithMessage(Resource.MassTransferError6);

            RuleForEach(c => c.Item).SetValidator(new MassTransferItemVMValidator());
        }
    }
}