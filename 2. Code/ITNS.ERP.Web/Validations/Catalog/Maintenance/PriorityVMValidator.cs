using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class PriorityVMValidator : AbstractValidator<PriorityVM>
    {
        public PriorityVMValidator()
        {
            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Name).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");
            RuleFor(r => r.Level).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Active).NotEmpty().WithMessage(Resource.Required);
        }
    }
}