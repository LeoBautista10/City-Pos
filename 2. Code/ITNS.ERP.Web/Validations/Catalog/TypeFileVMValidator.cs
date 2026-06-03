using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class TypeFileVMValidator : AbstractValidator<TypeFileVM>
    {

        public TypeFileVMValidator()
        {
            RuleFor(r => r.Code).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Code).Length(0, 10).WithMessage(Resource.MaxStringLength + "10");

            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Name).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");
            RuleFor(r => r.Description).MaximumLength(300).WithMessage(Resource.MaxStringLength + "300");

            When(r => r.SendEmail == true, () => {
                RuleFor(r => r.Emails).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.Emails).Length(0, 1000).WithMessage(Resource.MaxStringLength + "1000");
            });
        }
    }
}