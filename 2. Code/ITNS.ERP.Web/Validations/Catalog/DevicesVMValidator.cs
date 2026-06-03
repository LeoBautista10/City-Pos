using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class DevicesVMValidator : AbstractValidator<CompanyDevicesVM>
    {
        public DevicesVMValidator()
        {
            RuleFor(r => r.Code).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Code).MaximumLength(120).WithMessage(Resource.MaxStringLength + "10");
            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Name).MaximumLength(120).WithMessage(Resource.MaxStringLength + "120");
            RuleFor(r => r.IsItInputOrOutput).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Description).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Description).MaximumLength(300).WithMessage(Resource.MaxStringLength + "300");

        }
    }
}