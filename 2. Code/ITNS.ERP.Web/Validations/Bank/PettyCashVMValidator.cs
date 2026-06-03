using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Bank;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Bank
{
    public class PettyCashVMValidator  : AbstractValidator<PettyCashVM>
    {
        public PettyCashVMValidator()
        {
            RuleFor(r => r.PettyCashManagerId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.CreditLimit).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.CreditLimit).GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");

        }
        
    }
}