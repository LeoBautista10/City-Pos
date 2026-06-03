using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Finance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Finance.PettyCash
{
    public class PettyCashRequestsVMValidator: AbstractValidator<PettyCashRequestsVM>
    {
        public PettyCashRequestsVMValidator()
        {
            RuleFor(r => r.PettyCashId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.RequestDescription).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r=>r.RequestDescription).MaximumLength(600).WithMessage(Resource.MaxStringLength + "600");
            RuleFor(r=>r.AmountRequest).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.AmountRequest).GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");
            When(a => a.FoliosRequired == true, () =>
            {
                RuleFor(r => r.FoliosToAttend).NotNull().WithMessage(Resource.Required);
                RuleForEach(c => c.FoliosToAttend).SetValidator(new PettyCashRequestsFoliosVMValidator());
            });
            
        }


    }
}