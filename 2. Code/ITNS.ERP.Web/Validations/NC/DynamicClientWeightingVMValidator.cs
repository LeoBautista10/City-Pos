using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.NC.Dynamic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.NC
{
    public class DynamicClientWeightingVMValidator : AbstractValidator<DynamicClientWeightingVM>
    {
        public DynamicClientWeightingVMValidator()
        {
            RuleFor(r => r.Ponderacion).NotEmpty().WithMessage(Resource.Required);
        }
    }
}