using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ITNS.ERP.Web.ViewModels.HeyBank;
using ITNS.ERP.Localization;

namespace ITNS.ERP.Web.Validations.HeyBank.DATR.Parameters
{
    public class ParametersValidatorVM : AbstractValidator<ParametersVM>
    {
        public ParametersValidatorVM()
        {

            RuleFor(x => x.Nombre)
                .NotEmpty().WithMessage(Resource.Required)
                .MaximumLength(50).WithMessage($"{Resource.MaxStringLength} 50");


            RuleFor(x => x.Valor)
                .NotEmpty().WithMessage(Resource.Required);
        }

    }
}