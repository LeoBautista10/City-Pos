using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Maintenances;

namespace ITNS.ERP.Web.Validations.Maintenances
{
    public class MaintenanceVMValidator : AbstractValidator<MaintenanceVM>
    {
        public MaintenanceVMValidator()
        {
            RuleFor(r => r.TypeMaintenanceId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.ObjectMaintenanceId).NotEmpty().WithMessage(Resource.Required);

            When(m => m.ObjectMaintenanceId != null && m.ObjectMaintenanceId == 1, () => {
                RuleFor(r => r.MachineId).NotEmpty().WithMessage(Resource.Required);
            });

            When(m => m.ObjectMaintenanceId != null && m.ObjectMaintenanceId != 1, () => {
                RuleFor(r => r.Object).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.Object).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");
            });

            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Name).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.Description).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Description).Length(0, 1000).WithMessage(Resource.MaxStringLength + "1000");

            RuleFor(r => r.LessonLearned).Length(0, 1000).WithMessage(Resource.MaxStringLength + "1000");

            RuleFor(r => r.MaintenanceDate).NotEmpty().WithMessage(Resource.Required);
        }
    }
}