using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Production.Record;

namespace ITNS.ERP.Web.Validations.Production.Record
{
    public class FinishedMaterialVMValidator : AbstractValidator<FinishedMaterialVM>
    {
        public FinishedMaterialVMValidator()
        {
            RuleFor(a => a.PlanningHeadId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(a => a.Quantity).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.Quantity).GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");

            RuleFor(r => r.Observation).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");
        }
    }
}