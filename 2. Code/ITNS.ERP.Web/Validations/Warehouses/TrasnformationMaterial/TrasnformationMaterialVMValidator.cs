using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Warehouses.TransformationMaterial;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Warehouses.TrasnformationMaterial
{
    public class TrasnformationMaterialVMValidator : AbstractValidator<TransformationMaterialVM>
    {
        public TrasnformationMaterialVMValidator()
        {
            RuleFor(r => r.WarehouseId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.Product_MP).NotNull().WithMessage(Resource.AddAtLeastOneArticle);
            RuleFor(r => r.Product_PT).NotNull().WithMessage(Resource.AddAtLeastOneArticle);

            RuleFor(r => r.Comments).MaximumLength(300).WithMessage(Resource.MaxStringLength+" 300");

            RuleForEach(c => c.Product_MP).SetValidator(new TrasnformationMaterialItemMPVMValidator());
           RuleForEach(c => c.Product_PT).SetValidator(new TrasnformationMaterialItemPTVMValidator());
        }
    }
}