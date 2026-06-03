using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.NC.Dynamic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.NC
{
    public class DynamicCreditPointsVMValidator : AbstractValidator<DynamicCreditPointsVM>
    {
        public DynamicCreditPointsVMValidator()
        {
            RuleFor(r => r.Puntos).NotEmpty().WithMessage(Resource.Required);
        }
    }
}