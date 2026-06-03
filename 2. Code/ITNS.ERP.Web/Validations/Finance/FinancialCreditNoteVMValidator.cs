using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Finance.CreditNotes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Finance
{
    public class FinancialCreditNoteVMValidator : AbstractValidator<FinancialCreditNoteVM>
    {
        public FinancialCreditNoteVMValidator()
        { 

            RuleFor(r => r.CustomerId).NotEmpty()
                .WithMessage(Resource.Required);

            RuleFor(r => r.CurrencyId).NotEmpty()
                .WithMessage(Resource.Required);

           

            RuleFor(r => r.DiscountAmount).NotEmpty()
                .WithMessage(Resource.Required);

            RuleFor(r => r.DiscountAmount).GreaterThan(0)
                .WithMessage(Resource.GreaterThan + " 0");

            RuleFor(r => r.Observations).Length(0, 250)
               .WithMessage(Resource.MaxStringLength + "250");

            RuleFor(r => r.CurrencyId).NotEmpty()
              .WithMessage(Resource.Required);

            RuleFor(r => r.WayToPayId).NotEmpty()
                .WithMessage(Resource.Required);

          

            RuleFor(r => r.Percentage).NotEmpty()
                .WithMessage(Resource.Required);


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