using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Model.System.enums;
using ITNS.ERP.Web.Validations.Service;
using ITNS.ERP.Web.ViewModels;
using ITNS.ERP.Web.ViewModels.Finance.CancellationInvoice;

namespace ITNS.ERP.Web.Validations
{
    public class ANP_ProcessVMValidator : AbstractValidator<ANP_ProcessVM>
    {
        public ANP_ProcessVMValidator()
        {
            RuleFor(r => r.TypeProcess).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.FolioInstructionProcess).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.TypePackingId).NotNull().WithMessage(Resource.Required);
            //RuleFor(r => r.QuantityPacking).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.Observation).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.QuantityPacking)
         .NotNull().WithMessage(Resource.Required)
         .GreaterThan(0).WithMessage(Resource.GreaterThanZero);
        }
    }
}