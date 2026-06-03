using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.RequestQuotations;

namespace ITNS.ERP.Web.Validations.RequestQuotations
{
    public class QuoterProcessVMValidator : AbstractValidator<RQ_QuoterProcessVM>
    {
        public QuoterProcessVMValidator()
        {
            RuleFor(r => r.Hours).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");
            RuleFor(r => r.MachineHourCost).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");
            RuleFor(r => r.Machine).MaximumLength(120).WithMessage(Resource.MaxStringLength + "120");
            RuleFor(r => r.CostMachine).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");
            RuleFor(r => r.ManHourCost).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");
            RuleFor(r => r.CostMan).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");
        }
    }
}