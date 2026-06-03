using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class SellerCenterVMValidations: AbstractValidator<SellerCenterVM>
    {
        public SellerCenterVMValidations()
        {
            RuleFor(a => a.Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Code).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Code).MaximumLength(10).WithMessage(Resource.MaxStringLength + "10");
            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Name).MaximumLength(120).WithMessage(Resource.MaxStringLength + "120");
            
            RuleFor(r => r.Description).MaximumLength(300).WithMessage(Resource.MaxStringLength + "300");

            RuleFor(a => a.Url).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.PrivateKey).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.PublicKey).NotEmpty().WithMessage(Resource.Required);
            //RuleFor(r => r.CustomerId).NotEmpty().WithMessage(Resource.Required);

            //RuleFor(r => r.ApiCode).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.ApiCode).MaximumLength(30).WithMessage(Resource.MaxStringLength + "30");

            //RuleFor(r => r.Operator).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Operator).MaximumLength(30).WithMessage(Resource.MaxStringLength + "30");
        }
    }
}