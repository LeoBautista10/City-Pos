using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.RequestQuotations;

namespace ITNS.ERP.Web.Validations.RequestQuotations
{
    public class OpeningQuoteRequestVMValidator : AbstractValidator<OpeningQuoteRequestVM>
    {
        public OpeningQuoteRequestVMValidator()
        {
            RuleFor(r => r.ProductName).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.ProductName).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.ProyectName).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.ProyectName).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.CustumerId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.PartCustomer).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PartCustomer).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.Contact).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Contact).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.DateApplication).NotEmpty().WithMessage(Resource.Required);
        }
    }
}