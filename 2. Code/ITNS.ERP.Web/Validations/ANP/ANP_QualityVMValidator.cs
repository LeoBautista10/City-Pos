using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Model.System.enums;
using ITNS.ERP.Web.Validations.Service;
using ITNS.ERP.Web.ViewModels;
using ITNS.ERP.Web.ViewModels.Finance.CancellationInvoice;


namespace ITNS.ERP.Web.Validations
{
    public class ANP_QualityVMValidator : AbstractValidator<ANP_QualityVM>
    {
        public ANP_QualityVMValidator()
        {
            RuleFor(r => r.Observation).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.PPAP).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.SpecialIndcation).NotNull().WithMessage(Resource.Required);
        }
    }
}