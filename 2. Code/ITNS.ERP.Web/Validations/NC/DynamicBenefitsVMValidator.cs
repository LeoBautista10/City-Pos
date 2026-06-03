using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.NC.Dynamic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.NC
{
    public class DynamicBenefitsVMValidator : AbstractValidator<DynamicBenefitsVM>
	{
		public DynamicBenefitsVMValidator()
        {
            RuleFor(r => r.Valor).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Valor).GreaterThanOrEqualTo(0).WithMessage(Resource.TheAmountMustBeGreaterThan);

            RuleFor(r => r.Enganche).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Intereses).NotEmpty().WithMessage(Resource.Required);
        }
    }
}