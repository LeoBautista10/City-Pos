using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog.PriceLists;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog.PriceLists
{
    public class PriceListItemsVMValidator: AbstractValidator<PriceListItemsVM>
    {
        public PriceListItemsVMValidator() {
            this.RuleFor(a => a.Cat_ItemId).NotNull().WithMessage(Resource.Required);
            this.RuleFor(a => a.Price).GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");
            //.NotNull().WithMessage(Resource.Required)

        }
    }
}