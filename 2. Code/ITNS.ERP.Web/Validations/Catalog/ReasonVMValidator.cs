using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class ReasonVMValidator : AbstractValidator<ReasonVM>
    {
        public ReasonVMValidator() 
        {
            RuleFor(r => r.Code).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Code).MaximumLength(3).WithMessage(Resource.MaxStringLength + " 3");
            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Name).MaximumLength(120).WithMessage(Resource.MaxStringLength + " 120");
            RuleFor(m => m.Description).MaximumLength(300).WithMessage(Resource.MaxStringLength + " 300");
            RuleFor(a => a.Group).NotEmpty().WithMessage(Resource.Required);
        }
    }
}