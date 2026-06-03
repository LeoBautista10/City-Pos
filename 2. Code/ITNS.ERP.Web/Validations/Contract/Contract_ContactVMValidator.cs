using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels;
using ITNS.ERP.Web.ViewModels.Contract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations
{
    public class Contract_ContactVMValidator : AbstractValidator<Contract_ContactVM>
    {
        public Contract_ContactVMValidator()
        {
            RuleFor(r => r.Phone).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Emails).EmailAddress().WithMessage(Resource.EmailInvalid);
        }
    }
}