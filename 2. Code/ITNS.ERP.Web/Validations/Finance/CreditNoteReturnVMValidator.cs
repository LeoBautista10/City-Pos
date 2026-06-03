using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Finance.CreditNotes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Finance
{
    public class CreditNoteReturnVMValidator : AbstractValidator<CreditNoteReturnVM>
    {
        public CreditNoteReturnVMValidator()
        {
            RuleFor(r => r.Observations).MaximumLength(250).WithMessage(Resource.MaxStringLength + "250");
            RuleFor(r => r.CustomerId).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.CurrencyId).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.WayToPayId).NotNull().WithMessage(Resource.Required);
            //RuleFor(r => r.PaymentMethodId).NotNull().WithMessage(Resource.Required);
            //RuleFor(r => r.CreditNoteConceptId).NotNull().WithMessage(Resource.Required);


            When(a => a.InEnglish == false, () =>
            {
                

                RuleFor(a => a.PaymentMethodId)
                    .NotEmpty()
                    .WithMessage(Resource.Required);

                RuleFor(a => a.CreditNoteConceptId)
                    .NotEmpty()
                    .WithMessage(Resource.Required);
            });
        }

    }
}