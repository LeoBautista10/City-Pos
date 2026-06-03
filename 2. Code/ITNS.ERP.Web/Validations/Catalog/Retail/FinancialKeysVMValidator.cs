using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog.Retail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog.Retail
{
    public class FinancialKeysVMValidator: AbstractValidator<FinancialKeysVM>
    {
        public FinancialKeysVMValidator()
        {
            RuleFor(r => r.Credential).NotEmpty().WithMessage(Resource.Required)
                                      .MaximumLength(120).WithMessage(Resource.MaxStringLength + " 120");
            RuleFor(r => r.CredentialId).NotEmpty().WithMessage(Resource.Required)
                                      .MaximumLength(120).WithMessage(Resource.MaxStringLength + " 120");
            

            RuleFor(r => r.Financial).NotNull().WithMessage(Resource.Required);
            
        }
    }
}