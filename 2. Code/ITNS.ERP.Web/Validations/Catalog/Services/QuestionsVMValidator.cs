using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog.Services
{
    public class QuestionsVMValidator: AbstractValidator<QuestionsVM>
    {
        public QuestionsVMValidator()
        {
            RuleFor(r => r.Code).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Code).MaximumLength(20).WithMessage(Resource.MaxStringLength + "20");

            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Name).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");
            RuleFor(r => r.Description).MaximumLength(300).WithMessage(Resource.MaxStringLength + "300");
            RuleFor(r => r.TyepAnswer).NotEmpty().WithMessage(Resource.Required);
        }
    }
}