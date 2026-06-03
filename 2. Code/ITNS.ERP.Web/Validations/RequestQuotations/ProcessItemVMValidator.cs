using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.RequestQuotations;

namespace ITNS.ERP.Web.Validations.RequestQuotations
{
    public class ProcessItemVMValidator : AbstractValidator<RQ_ProcessItemVM>
    {
        public ProcessItemVMValidator()
        {
            RuleFor(r => r.Order).NotEmpty().WithMessage(Resource.Required);
        }
    }
}