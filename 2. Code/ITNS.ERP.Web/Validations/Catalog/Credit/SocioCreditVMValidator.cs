using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog.Credit
{
    public class SocioCreditVMValidator : AbstractValidator<SocioCreditVM>
    {
        public SocioCreditVMValidator()
        {
            RuleFor(r => r.Code).NotEmpty().WithMessage(Resource.CodeRequired);
            RuleFor(r => r.Code).MaximumLength(10).WithMessage(Resource.MaxStringLength + " 10");

            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.NameRequired);
            RuleFor(r => r.Name).MaximumLength( 120).WithMessage(Resource.MaxStringLength + " 120");


            RuleFor(r => r.Email).NotEmpty().WithMessage(Resource.EmailIsRequired);
            RuleFor(r => r.Email).MaximumLength(100).WithMessage(Resource.MaxStringLength + " 2000");
            RuleFor(x => x.Email)
            .Must(email =>
            {
                return ValidEmailList(email, out var invalidEmail);
            })
            .WithMessage(email =>
            {
                ValidEmailList(email.Email, out var invalidEmail);
                return invalidEmail != null
                    ? $"{Resource.EmailInvalid} \"{invalidEmail}\""
                    : "";
            });


            RuleFor(r => r.ConveniosId)
                .Cascade(CascadeMode.StopOnFirstFailure)
                .NotNull().WithMessage(Resource.YouMustSelectAtLeastOneAgreement)
                .Must(a => a.Count > 0).WithMessage(Resource.YouMustSelectAtLeastOneAgreement);




        }
        private bool ValidEmailList(string emails, out string invalidEmail)
        {
            invalidEmail = null;

            if (string.IsNullOrWhiteSpace(emails))
                return false;

            var emailArray = emails
                .Split(new[] { ',' }, StringSplitOptions.None) 
                .Select(e => e.Trim())
                .ToList();

            if (emailArray.Any(e => string.IsNullOrWhiteSpace(e)))
            {
                invalidEmail = ""; 
                return false;
            }

            foreach (var email in emailArray)
            {
                if (!new EmailAddressAttribute().IsValid(email))
                {
                    invalidEmail = email;
                    return false;
                }
            }

            return true;
        }



    }
}