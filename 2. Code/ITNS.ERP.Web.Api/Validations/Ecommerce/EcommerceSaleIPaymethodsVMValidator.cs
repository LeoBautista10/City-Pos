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
    public class EcommerceSaleIPaymethodsVMValidator : AbstractValidator<PaymentMethods>
    {
        public EcommerceSaleIPaymethodsVMValidator()
        {
            RuleFor(r => r.PaymentMethod_Code).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Amount).NotEmpty().WithMessage(Resource.Required)
                                    .GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");
            

        }
    }
}