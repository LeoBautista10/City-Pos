using FluentValidation;
using ITNS.ERP.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.Validations.Sale
{
    public class SaleVMValidator : AbstractValidator<ViewModels.Sale.SaleVM>
    {
        public SaleVMValidator()
        {
            RuleFor(r => r.CustumerName).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.CompanyRFC).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.CompanyRFC).MaximumLength(20).WithMessage(Resource.MaxStringLength + " 20");
            RuleFor(r => r.CustomerRFC).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.CustomerRFC).MaximumLength(20).WithMessage(Resource.MaxStringLength + " 20");
            RuleFor(r => r.CreatedDate).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.CreatedUserName).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.RequiredDate).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.Items).NotNull().WithMessage(Resource.AddAtLeastOneArticle);
            RuleForEach(c => c.Items).SetValidator(new SaleItemVMValidator());
        }
    }
}