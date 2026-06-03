using FluentValidation;
using ITNS.ERP.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.Validations.Ecommerce
{
    public class EcommerceSaleVMValidator: AbstractValidator<ViewModels.Sale.Ecommerce.POSVM>
    {
        public EcommerceSaleVMValidator()
        {
            RuleFor(r => r.BranchOffice_Code).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.TransacctionId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Items).NotNull().WithMessage(Resource.AddAtLeastOneArticle);
            RuleForEach(c => c.Items).SetValidator(new EcommerceSaleItemsVMValidator());
            
        }
        
    }
}