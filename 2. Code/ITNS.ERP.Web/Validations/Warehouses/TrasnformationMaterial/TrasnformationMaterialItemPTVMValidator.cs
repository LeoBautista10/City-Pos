using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Warehouses.TransformationMaterial;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Warehouses.TrasnformationMaterial
{
    public class TrasnformationMaterialItemPTVMValidator : AbstractValidator<TransformationMaterialItemVM>
    {
        public TrasnformationMaterialItemPTVMValidator()
        {
            RuleFor(r => r.ArticleId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.UMId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Amount).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Comments).MaximumLength(300).WithMessage(Resource.MaxStringLength + " 300");
            //RuleFor(r => r.JsonLots).NotEmpty().WithMessage(Resource.Required);
        }
    }
}