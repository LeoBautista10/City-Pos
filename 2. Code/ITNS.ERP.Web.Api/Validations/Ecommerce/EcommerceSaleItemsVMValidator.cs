using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.Api.ViewModels.Sale;
using ITNS.ERP.Web.Api.ViewModels.Sale.Ecommerce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.Validations.Ecommerce
{
    public class EcommerceSaleItemsVMValidator: AbstractValidator<Items>
    {
        public EcommerceSaleItemsVMValidator()
        {
            RuleFor(r => r.ItemId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Quantity).NotEmpty().WithMessage(Resource.Required)
                                    .GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");
            RuleFor(r => r.UnitPrice).NotEmpty().WithMessage(Resource.Required)
                                    .GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");

        }
    }
}