using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.Api.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.Validations.Ecommerce
{
    public class InvoicesByYMREVMValidator : AbstractValidator<InvoicesByYMREVM>
    {
        public InvoicesByYMREVMValidator()
        {
            RuleFor(a => a.Year).NotEmpty().WithMessage(Resource.Required);

            RuleFor(a => a.Month)
                                .NotEmpty().WithMessage(Resource.Required)
                                .InclusiveBetween(1, 12)
                                .WithMessage("El mes debe estar entre 1 y 12.");

            RuleFor(a => a.RFC).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.RFC).MaximumLength(13).WithMessage(Resource.MaxStringLength + " 13");


            RuleFor(p => p.Email).NotEmpty().WithMessage(Resource.Required);
            RuleFor(p => p.Email).EmailAddress().WithMessage(Resource.EmailInvalid);
            RuleFor(r => r.Email).MaximumLength(1000).WithMessage(Resource.MaxStringLength + "120");
        }
    }
}