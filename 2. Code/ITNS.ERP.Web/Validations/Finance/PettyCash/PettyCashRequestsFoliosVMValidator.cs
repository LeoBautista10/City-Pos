using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Finance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Finance.PettyCash
{
    public class PettyCashRequestsFoliosVMValidator : AbstractValidator<PettyCashRequestsFoliosVM>
    {
        public PettyCashRequestsFoliosVMValidator()
        {
            RuleFor(a => a.FolioId).NotNull().WithMessage(Resource.Required);
        }
    }
}