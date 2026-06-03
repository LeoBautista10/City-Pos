using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog.Ecommerce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Ecommerce
{
    public class EcommerceItemVMValidator : AbstractValidator<EcommerceItemVM>
    {
        public EcommerceItemVMValidator()
        {
            RuleFor(r => r.Name).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");
            RuleFor(r => r.Description).MaximumLength(1500).WithMessage(Resource.MaxStringLength + "1500");

            
            RuleFor(r => r.DescriptionUS).Length(0, 1500).WithMessage(Resource.MaxStringLength + "1500");

            RuleFor(r => r.GroupId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.SubgroupId).NotEmpty().WithMessage(Resource.Required);
        }
    }
}