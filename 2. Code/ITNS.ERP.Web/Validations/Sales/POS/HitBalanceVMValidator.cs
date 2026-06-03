using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Sales.POS.HitBalance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Sales.POS
{
    public class HitBalanceVMValidator : AbstractValidator<HitBalanceVM>
    {
        public HitBalanceVMValidator()
        {
            When(a => a.Action == "Create", () => {
                RuleFor(r => r.TrasanccionDate).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.FileUpload).NotNull().WithMessage(Resource.Required);
            });
        }
    }
}