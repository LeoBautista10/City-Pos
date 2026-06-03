using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog.Insaurce;
using ITNS.ERP.Web.ViewModels.Catalog.POS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.Validations.Catalog.POS
{
    public class HitchVMValidator : AbstractValidator<PayJoy_Discount_TabVM>
    {
        public HitchVMValidator()
        {
            RuleFor(r => r.Min).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Max).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PercentageDiscount).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Coupon).NotEmpty().WithMessage(Resource.Required);
        }
    }
}