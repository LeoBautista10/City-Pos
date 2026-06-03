using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class LegendInvoiceVMValidator : AbstractValidator<LegendInvoiceVM>
    {
        public LegendInvoiceVMValidator()
        {
            RuleFor(r => r.Code).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Code).MaximumLength(20).WithMessage(Resource.MaxStringLength + " 20");
            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Name).MaximumLength(120).WithMessage(Resource.MaxStringLength + " 120");
            RuleFor(m => m.Description).MaximumLength(2000).WithMessage(Resource.MaxStringLength + " 2000");
            RuleFor(r => r.Description).NotEmpty().WithMessage(Resource.Required);

        }
    }
}