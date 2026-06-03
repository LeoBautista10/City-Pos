using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog.Retail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog.Retail
{
    public class Retail_DownPRangeFinancialVMValidator: AbstractValidator<Retail_DownPRangeFinancialVM>
    {
        public Retail_DownPRangeFinancialVMValidator()
        {
            RuleFor(r => r.Retail_DownPaymentRangesId).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.Financial).NotNull().WithMessage(Resource.Required);

            RuleFor(r => r.Description).MaximumLength(250).WithMessage(Resource.MaxStringLength + "{300}");
            RuleFor(r => r.PercentageDiscount).NotNull().WithMessage(Resource.Required)
                                             .GreaterThanOrEqualTo(0).WithMessage(Resource.GreaterThanOrEqualTo + " 0");
            RuleFor(r => r.Coupon).NotNull().WithMessage(Resource.Required)
                .GreaterThanOrEqualTo(0).WithMessage(Resource.GreaterThanOrEqualTo + " 0");

        }
    }
}