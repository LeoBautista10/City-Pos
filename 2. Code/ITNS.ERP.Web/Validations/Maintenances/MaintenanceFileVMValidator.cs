using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Maintenances;

namespace ITNS.ERP.Web.Validations.Maintenances
{
    public class MaintenanceFileVMValidator : AbstractValidator<MaintenanceFileVM>
    {
        public MaintenanceFileVMValidator()
        {
            RuleFor(r => r.Name).MaximumLength(60).WithMessage(Resource.MaxStringLength + "60");
        }
    }
}