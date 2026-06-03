using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.NC.Dynamic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.NC
{
    public class DynamicRenewalPointsVMValidator : AbstractValidator<DynamicRenewalPointsVM>
    {
        public DynamicRenewalPointsVMValidator()
        {
            RuleFor(r => r.Valor).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Valor).GreaterThanOrEqualTo(0).WithMessage(Resource.TheAmountMustBeGreaterThan);

            RuleFor(r => r.Puntos).NotEmpty().WithMessage(Resource.Required);
        }
    }
}