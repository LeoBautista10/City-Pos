using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class RecargasRegionVMValidator : AbstractValidator<RecargasRegionVM>
    {
        public RecargasRegionVMValidator()
        {
            RuleFor(r => r.Code).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Code).MaximumLength(120).WithMessage(Resource.MaxStringLength + "10");
            RuleFor(r => r.Value).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Value).MaximumLength(120).WithMessage(Resource.MaxStringLength + "100");
        }
    }
}