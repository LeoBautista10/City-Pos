using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Model.System.enums;
using ITNS.ERP.Web.Validations.Service;
using ITNS.ERP.Web.ViewModels;
using ITNS.ERP.Web.ViewModels.Finance.CancellationInvoice;

namespace ITNS.ERP.Web.Validations
{
    public class ANP_EngineeringVMValidator : AbstractValidator<ANP_EngineeringVM>
    {
        public ANP_EngineeringVMValidator()
        {
            RuleFor(r => r.Observation).NotNull().WithMessage(Resource.Required);
        }
    }
}