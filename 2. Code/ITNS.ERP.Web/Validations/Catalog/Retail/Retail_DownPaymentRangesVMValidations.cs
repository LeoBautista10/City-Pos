using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog.Retail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog.Retail
{
    public class Retail_DownPaymentRangesVMValidations: AbstractValidator<Retail_DownPaymentRangesVM>
    {
        public Retail_DownPaymentRangesVMValidations()
        {
            RuleFor(r => r.Description).MaximumLength(250).WithMessage(Resource.MaxStringLength + "{300}");
            RuleFor(r => r.Min).NotNull().WithMessage(Resource.Required)
                .GreaterThanOrEqualTo(0).WithMessage(Resource.GreaterThanOrEqualTo + " 0");

            RuleFor(r => r.Max).NotNull().WithMessage(Resource.Required)
             .GreaterThanOrEqualTo(0).WithMessage(Resource.GreaterThanOrEqualTo + " 0");

            RuleFor(r => r.Min).LessThanOrEqualTo(r => r.Max).WithMessage(Resource.LessThanOrEqualTo + " " + Resource.MaximumRange);
          
        }
    }
}