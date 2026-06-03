using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.RequestQuotations;

namespace ITNS.ERP.Web.Validations.RequestQuotations
{
    public class QuoterMaterialVMValidator : AbstractValidator<RQ_QuoterMaterialVM>
    {
        public QuoterMaterialVMValidator()
        {
            RuleFor(r => r.MaterialCode).MaximumLength(120).WithMessage(Resource.MaxStringLength + "120");
            RuleFor(r => r.UnitOfMeasure).MaximumLength(120).WithMessage(Resource.MaxStringLength + "120");
            RuleFor(r => r.CostFreeOnBoard).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");
            RuleFor(r => r.CalculationOfMaterial).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");
            RuleFor(r => r.SubTotal).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");
        }
    }
}