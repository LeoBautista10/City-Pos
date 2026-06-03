using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class ApiKeyVMValidator : AbstractValidator<ApiKeyVM>
    {
        public ApiKeyVMValidator()
        {
            RuleFor(r => r.Key).NotEmpty()
               .WithMessage(Resource.Required);
        }
    }
}