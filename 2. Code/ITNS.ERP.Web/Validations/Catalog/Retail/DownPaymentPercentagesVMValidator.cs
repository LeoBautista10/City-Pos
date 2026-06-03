using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog.Retail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog.Retail
{
    public class DownPaymentPercentagesVMValidator: AbstractValidator<DownPaymentPercentagesVM>
    {
        public DownPaymentPercentagesVMValidator()
        {
            RuleFor(r => r.Description).MaximumLength(250).WithMessage(Resource.MaxStringLength + "300");
            RuleFor(r => r.GroupId).NotNull().WithMessage(Resource.Required);

            RuleFor(r => r.Days).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.Percentage).NotNull().WithMessage(Resource.Required);
        }
    }
}