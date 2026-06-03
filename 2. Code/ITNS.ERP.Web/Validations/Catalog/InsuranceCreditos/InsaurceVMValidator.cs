using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog.Insaurce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.Validations.Catalog.Insaurce
{
    public class InsaurceVMValidator : AbstractValidator<InsaurceVM>
    {
        public InsaurceVMValidator()
        {
            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.NameRequired)
                                .MaximumLength(120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(a => a.Description).MaximumLength(300).WithMessage(Resource.MaxStringLength + " 300");

            RuleFor(r => r.RangePrice1).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.RangePrice2).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PayYear).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PayMonth).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PayWeek).NotEmpty().WithMessage(Resource.Required);
        }
    }
}