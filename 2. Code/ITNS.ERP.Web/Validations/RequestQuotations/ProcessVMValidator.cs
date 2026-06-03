using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.RequestQuotations;

namespace ITNS.ERP.Web.Validations.RequestQuotations
{
    public class ProcessVMValidator : AbstractValidator<RQ_ProcessVM>
    {
        public ProcessVMValidator()
        {
            RuleFor(r => r.ProcessType).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.ToolingType).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.Tolerance).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.CompleteDraw).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.RecivedSample).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.MeasurementEquip).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.Cavities).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.PiecesPerPresentation).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.Observation).MaximumLength(250).WithMessage(Resource.MaxStringLength + "250");
            RuleFor(r => r.ProcessItem).NotNull().WithMessage(Resource.AtLeastOneProcess).OverridePropertyName("Process");

            RuleForEach(c => c.ProcessItem).SetValidator(new ProcessItemVMValidator());
        }
    }
}