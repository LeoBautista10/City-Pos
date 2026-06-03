using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.Api.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.Validations.Ecommerce
{
    public class POSInvoiceDataVMValidator : AbstractValidator<POSInvoiceDataVM>
    {
        public POSInvoiceDataVMValidator()
        {
            RuleFor(a => a.RFC).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.RFC).MaximumLength(13).WithMessage(Resource.MaxStringLength + " 13");

            RuleFor(a => a.NameCustomer).NotEmpty().WithMessage(Resource.Required);

            RuleFor(a => a.PostalCode).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.PostalCode).MaximumLength(5).WithMessage(Resource.MaxStringLength + " 5");

            RuleFor(p => p.Email).NotEmpty().WithMessage(Resource.Required);
            RuleFor(p => p.Email).EmailAddress().WithMessage(Resource.EmailInvalid);
            RuleFor(r => r.Email).MaximumLength(1000).WithMessage(Resource.MaxStringLength + "120");
           

        }
    }
}