using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels;
using ITNS.ERP.Web.ViewModels.Finance.CancellationInvoice;

namespace ITNS.ERP.Web.Validations
{
    public class Folio_Questions_AnswerVMValidator : AbstractValidator<Folio_Questions_AnswerVM>
    {
        public Folio_Questions_AnswerVMValidator()
        {
            
            RuleFor(r => r.Answer).NotEmpty().WithMessage(Resource.Required);
            //RuleFor(r => r.Level).NotEmpty().WithMessage(Resource.Required);
        }
    }
}