using FluentValidation;
using ITNS.ERP.Web.ViewModels.RequestQuotations;

namespace ITNS.ERP.Web.Validations.RequestQuotations
{
    public class RequestQuotationVMValidator : AbstractValidator<RequestQuotationVM>
    {
        public RequestQuotationVMValidator()
        {
            RuleFor(c => c.MaterialData).SetValidator(new MaterialDataVMValidator());
        }
    }
}