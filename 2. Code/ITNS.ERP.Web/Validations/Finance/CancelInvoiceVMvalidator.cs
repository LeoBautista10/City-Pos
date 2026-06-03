using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Finance.CancellationInvoice;
using ITNS.ERP.Web.ViewModels.Finance.CreditNotes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Finance
{
    public class CancelInvoiceVMvalidator : AbstractValidator<CancellationInvoiceVM>
    {
        public CancelInvoiceVMvalidator()
        {
            RuleFor(r => r.Observations).Length(0, 250)
                .WithMessage(Resource.MaxStringLength + "250");

            RuleFor(r => r.CustomerId).NotEmpty()
                .WithMessage(Resource.Required);

            RuleFor(r => r.Cat_CurrencyId).NotEmpty()
              .WithMessage(Resource.Required);

            RuleFor(r => r.Cat_SAT_WayToPayId).NotEmpty()
                .WithMessage(Resource.Required);

            RuleFor(r => r.Cat_SAT_PaymentMethodId).NotEmpty()
                .WithMessage(Resource.Required);

       
        }

    }
}