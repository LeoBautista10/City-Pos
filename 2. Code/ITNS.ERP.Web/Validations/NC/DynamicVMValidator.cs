using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.NC.Dynamic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.NC
{
    public class DynamicVMValidator : AbstractValidator<DynamicVM>
    {
        public DynamicVMValidator()
        {
            RuleFor(r => r.PonderacionCliente).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PonderacionCredito).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PonderacionRenovacion).NotEmpty().WithMessage(Resource.Required);
        }
    }
}