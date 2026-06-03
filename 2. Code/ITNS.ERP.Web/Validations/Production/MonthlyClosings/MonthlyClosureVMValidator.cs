using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Production.MonthlyClosings;

namespace ITNS.ERP.Web.Validations.Production.MonthlyClosings
{
    public class MonthlyClosureVMValidator : AbstractValidator<MonthlyClosureVM>
    {
        public MonthlyClosureVMValidator()
        {
            RuleFor(a => a.RealTotalMaterial).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.RealTotalMaterial).GreaterThan(0).WithMessage(Resource.GreaterThan + ": 0");

            RuleFor(a => a.RealTotalMan).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.RealTotalMan).GreaterThan(0).WithMessage(Resource.GreaterThan + ": 0");

            RuleFor(a => a.RealTotalMachine).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.RealTotalMachine).GreaterThan(0).WithMessage(Resource.GreaterThan + ": 0");

            RuleFor(a => a.RealTotal).NotEmpty().WithMessage(Resource.Required);
        }
    }
}