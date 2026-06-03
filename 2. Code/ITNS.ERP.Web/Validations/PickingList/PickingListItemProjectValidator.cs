using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.PickingList
{
    public class PickingListItemProjectValidator: AbstractValidator<SaleProjectItemVM>
    {
        public PickingListItemProjectValidator()
        {
            //When(a => a.Import != null && a.Import > 0, () => {
            //    RuleFor(a => a.Import).LessThanOrEqualTo(a => a.Percentage).WithMessage(Resource.ExceedTheAmountToBeDelivered);
            //});

        }
        
    }
}