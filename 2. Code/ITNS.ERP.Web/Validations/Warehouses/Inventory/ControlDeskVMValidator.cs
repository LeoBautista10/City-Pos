using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Warehouses.Inventory;

namespace ITNS.ERP.Web.Validations.Warehouses.Inventory
{
    public class ControlDeskVMValidator : AbstractValidator<ControlDeskVM>
    {
        public ControlDeskVMValidator()
        {
            RuleFor(r => r.CountFinal).NotEmpty().WithMessage(Resource.Required);
        }
    }
}