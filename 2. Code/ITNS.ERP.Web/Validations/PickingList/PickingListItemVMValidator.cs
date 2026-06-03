using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.PickingList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.PickingList
{
    public class PickingListItemVMValidator: AbstractValidator<PickingListItemVM>
    {
        public PickingListItemVMValidator(string Action)
        {
            RuleFor(r => r.Observations).MaximumLength(300).WithMessage(Resource.MaxStringLength + "300");

            When(r => r.QuantityPickingList != null && (Action== "NewPinckingListV2"|| Action== "SupplyPickingListV2"), () =>
            {
               // RuleFor(r => r.QuantityPickingList).LessThanOrEqualTo(r => r.ToDeliver).WithMessage(Resource.LessThanOrEqualTo + " " + Resource.ToDeliver);

                When(r => r.ItsSerie == true && r.QuantityPickingList>0, () => {
                    RuleFor(r => r.NoSeries).NotEmpty().WithMessage(Resource.Required);
                });

                
            });
            //RuleFor(r => r.QuantityPickingList).GreaterThan(0).WithMessage(Resource.GreaterThanZero);
        }

    }
}