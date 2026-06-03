using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.RequestQuotations;

namespace ITNS.ERP.Web.Validations.RequestQuotations
{
    public class ProductionVMValidator : AbstractValidator<RQ_ProductionVM>
    {
        public ProductionVMValidator()
        {
            RuleFor(r => r.ProcessingCapacity).NotNull().WithMessage(Resource.Required);

            RuleFor(r => r.InstallationCapacity).NotNull().WithMessage(Resource.Required);

            RuleFor(r => r.EstimatedAmountForMonthlyDelivery).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");

            RuleFor(r => r.PartsHours).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");

            RuleFor(r => r.Time).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");

            RuleFor(r => r.AgreeTypeTooling).NotNull().WithMessage(Resource.Required);

            RuleFor(r => r.AgreeTypeMachinery).NotNull().WithMessage(Resource.Required);

            RuleFor(r => r.Presentation).NotNull().WithMessage(Resource.Required);

            RuleFor(r => r.ProductionObservation).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.ProductionObservation).MaximumLength(250).WithMessage(Resource.MaxStringLength + "250");

            RuleFor(r => r.ProductionProcessList).NotNull().WithMessage(Resource.AtLeastOneProcess).OverridePropertyName("Process");
            RuleForEach(c => c.ProductionProcessList).SetValidator(new ProductionProcessVMValidator());
        }
    }
}