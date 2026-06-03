using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Sales
{
    public class ExitNoteItemsValidator : AbstractValidator<SaleItemVM>
    {
   

        public ExitNoteItemsValidator()
        {
            RuleFor(r => r.ArticleId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.UnitOfMeasureId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Amount).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Amount).GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");
            RuleFor(r => r.Tare).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Tare).GreaterThanOrEqualTo(0).WithMessage(Resource.GreaterThanOrEqualTo + " 0");
            RuleFor(r => r.Comments).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");
        }


        
    }
}