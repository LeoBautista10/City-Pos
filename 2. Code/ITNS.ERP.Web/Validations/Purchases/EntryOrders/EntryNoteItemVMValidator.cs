using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Purchases.EntryNote;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Purchases.EntryOrders
{
    public class EntryNoteItemVMValidator: AbstractValidator<EntryNoteItemVM>
    {
        public EntryNoteItemVMValidator(string action)
        {

            RuleFor(a => a.ArticleId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.UnitOfMeasureConversionId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.NetWeight).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.NetWeight).GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");
            RuleFor(a => a.Tara).GreaterThanOrEqualTo(0).WithMessage(Resource.GreaterThanOrEqualTo + " 0");
            RuleFor(a => a.TotalWeight).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.TotalWeight).GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");

            switch (action)
            {
            
                case "AddCost":
                    RuleFor(a => a.UnitCost).NotEmpty().WithMessage(Resource.Required);
                    RuleFor(a => a.UnitCost).GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");
                    break;

                case "ReturnItems":
                    RuleFor(a => a.ToReturn).LessThanOrEqualTo(a => a.TotalWeight).WithMessage(Resource.LessThanOrEqualTo + " " + Resource.NetWeight);
                    RuleFor(a => a.ToReturn).LessThanOrEqualTo(a => a.PosibleToReturn).WithMessage(Resource.LessThanOrEqualTo + " " + Resource.PossibleToReturn);
                    break;
            }
        }

      
    }
}