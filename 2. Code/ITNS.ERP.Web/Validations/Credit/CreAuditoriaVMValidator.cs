using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Credit
{
    public class CreAuditoriaVMValidator : AbstractValidator<CreAuditoriaVM>
    {
        public CreAuditoriaVMValidator()
        {
            RuleFor(r => r.NameScript).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.NameScript).MaximumLength(200).WithMessage(Resource.MaxStringLength + "500");

            RuleFor(r => r.NameTable).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.NameTable).MaximumLength(30).WithMessage(Resource.MaxStringLength + "30");

            RuleFor(r => r.ScriptSQL).NotEmpty().WithMessage(Resource.Required);
        }
    }
}