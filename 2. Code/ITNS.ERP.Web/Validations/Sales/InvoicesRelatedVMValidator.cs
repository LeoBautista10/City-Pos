using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Invoice;


namespace ITNS.ERP.Web.Validations.Sales
{
    public class InvoicesRelatedVMValidator: AbstractValidator<InvoicesRelatedVM>
    {
        public InvoicesRelatedVMValidator()
        {
            RuleFor(a => a.InvoiceRelatedId).NotNull().WithMessage(Resource.Required);
            RuleFor(a => a.SAT_TypeRelationId).NotNull().WithMessage(Resource.Required);
        }
    }
}