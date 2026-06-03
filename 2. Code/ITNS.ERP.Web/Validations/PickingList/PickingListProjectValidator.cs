using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.PickingList
{
    public class PickingListProjectValidator : AbstractValidator<SaleProjectVM>
    {
        public PickingListProjectValidator()
        {
            //RuleForEach(r => r.Item)
            //    .Must(a => a.Import != null || a.Balance < a.Import).WithMessage(Resource.ExceedTheAmountToBeDelivered);
            RuleFor(r => r.Item).NotNull().WithMessage(Resource.AddAtLeastOneArticle);

            RuleForEach(r => r.Item).SetValidator(new PickingListItemProjectValidator());
            
        }
    }
}