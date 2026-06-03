using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Admin.CI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Admin.CI
{
    public class ItemKitsVMVAlidator : AbstractValidator<ItemKitsVM>
    {

        public ItemKitsVMVAlidator()
        {


            RuleFor(r => r.ItemId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.ItemCode).NotEmpty().WithMessage(Resource.Required);
            

            RuleFor(r => r.Quantity).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Quantity).GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");

            
        }
    }
}