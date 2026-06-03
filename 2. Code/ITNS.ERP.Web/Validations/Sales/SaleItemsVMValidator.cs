using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Sales
{
    public class SaleItemsVMValidator: AbstractValidator<SaleItemVM>
    {
        public SaleItemsVMValidator()
        {
            RuleFor(r => r.Amount).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Amount).GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");
            RuleFor(r => r.UnitPrice).NotEmpty().When(w => w.Gift == false).WithMessage(Resource.Required);
            RuleFor(r => r.UnitPrice).GreaterThan(0).When(w=> w.Gift==false).WithMessage(Resource.GreaterThan + " 0");
            RuleFor(r => r.Comments).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");
            RuleFor(r => r.RequiredDate).NotEmpty().WithMessage(Resource.Required);
            

        }
        
    }
}