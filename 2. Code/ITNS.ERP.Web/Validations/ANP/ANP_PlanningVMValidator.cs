using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Model.System.enums;
using ITNS.ERP.Web.Validations.Service;
using ITNS.ERP.Web.ViewModels;
using ITNS.ERP.Web.ViewModels.Finance.CancellationInvoice;

namespace ITNS.ERP.Web.Validations
{
    public class ANP_PlanningVMValidator : AbstractValidator<ANP_PlanningVM>
    {
        public ANP_PlanningVMValidator()
        {
            RuleFor(r => r.Observation).NotNull().WithMessage(Resource.Required);

          


        }
    }
}