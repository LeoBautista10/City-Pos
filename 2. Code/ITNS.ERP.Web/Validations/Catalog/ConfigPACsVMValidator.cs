using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class ConfigPACsVMValidator : AbstractValidator<ConfigPACsVM>
    {
       public ConfigPACsVMValidator()
        {
            RuleFor(r => r.PACId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.UserName).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.UserName).Length(0, 20).WithMessage(Resource.MaxStringLength + "50");
            RuleFor(r => r.Password).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.Password).Length(0, 30).WithMessage(Resource.MaxStringLength + "50");

            RuleFor(r => r.Active).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.Description).MaximumLength(300).WithMessage(Resource.Required);
        }

    }
}