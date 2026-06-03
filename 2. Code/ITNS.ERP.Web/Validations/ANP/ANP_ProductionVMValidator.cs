using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Model.System.enums;
using ITNS.ERP.Web.Validations.Service;
using ITNS.ERP.Web.ViewModels;
using ITNS.ERP.Web.ViewModels.Finance.CancellationInvoice;

namespace ITNS.ERP.Web.Validations
{
    public class ANP_ProductionVMValidator : AbstractValidator<ANP_ProductionVM>
    {
        public ANP_ProductionVMValidator()
        {
            RuleFor(r => r.Observation).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.Production_Drawing).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.Produiction_Suaje).NotNull().WithMessage(Resource.Required);
        }
    }
}