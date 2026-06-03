using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class CostCenterVMValidator:AbstractValidator<CostCenterVM>
    {
        public CostCenterVMValidator()
        {
            RuleFor(r => r.Cat_DepartamentId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Code).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Code).MaximumLength(10).WithMessage(Resource.MaxStringLength + " 10");
            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Name).MaximumLength(120).WithMessage(Resource.MaxStringLength + " 120");
            RuleFor(m => m.Description).MaximumLength(250).WithMessage(Resource.MaxStringLength + " 250");

        }
    }
}