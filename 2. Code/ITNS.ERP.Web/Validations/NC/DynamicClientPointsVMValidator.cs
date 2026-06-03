using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.NC.Dynamic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.NC
{
    public class DynamicClientPointsVMValidator : AbstractValidator<DynamicClientPointsGroupVM>
    {
        public DynamicClientPointsVMValidator()
        {
            RuleForEach(x => x.Items)
                .SetValidator(new DynamicClientPointVMValidator());
        }
    }
    public class DynamicClientPointVMValidator : AbstractValidator<DynamicClientPointsVM>
    {
        public DynamicClientPointVMValidator()
        {
            RuleFor(x => x.Puntos).NotEmpty().WithMessage(Resource.Required);
        }
    }
}