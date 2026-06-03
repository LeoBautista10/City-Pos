using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class BranchTypeVMValidator: AbstractValidator<BranchTypeVM>
    {
        public BranchTypeVMValidator()
        {
            RuleFor(r => r.Code).NotEmpty().WithMessage(Resource.Required)
                                .MaximumLength(10).WithMessage(Resource.MaxStringLength + "10");

            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required)
                                .MaximumLength(120).WithMessage(Resource.MaxStringLength + "120");
            RuleFor(r => r.Description).MaximumLength(300).WithMessage(Resource.MaxStringLength + " 300");
        }
    }
}