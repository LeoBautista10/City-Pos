using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Model.System.enums.Sales;
using ITNS.ERP.Web.ViewModels.PickingList;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.Validations.PickingList
{
    public class PickingListVMValidator : AbstractValidator<PickingListVM>
    {
        public PickingListVMValidator()
        {
            When(r => r.Action == "CancelPickingList"|| r.Action=="Cancel", () =>
            {
                RuleFor(r => r.ObservationsCancel).NotEmpty().WithMessage(Resource.Required)
                                                  .MaximumLength(300).WithMessage(Resource.MaxStringLength + "300");
            });

            When(m => m.Sys_TypeSaleId == 1, () =>
            {
                RuleFor(r => r.PiL_Observations).MaximumLength(300).WithMessage(Resource.MaxStringLength + "300");
                RuleFor(r => r.Lst_PickingListItem).NotNull().WithMessage(Resource.AddAtLeastOneArticle);
                When(r => r.Action == "NewPinckingListV2" || r.Action == "SupplyPickingListV2", () =>
                {
                    
                    RuleForEach(c => c.Lst_PickingListItem).SetValidator(new PickingListItemVMValidator("NewPinckingListV2" ));
                });

                When(r => r.Action != "NewPinckingListV2" && r.Action != "SupplyPickingListV2", () =>
                {
                    RuleForEach(c => c.Lst_PickingListItem).SetValidator(new PickingListItemVMValidator(""));
                });



            });

            When(m => m.Sys_TypeSaleId == 2, () =>
            {
                RuleFor(r => r.PiL_Observations).MaximumLength(1000).WithMessage(Resource.MaxStringLength + "1000");
                RuleFor(r => r.ProjectSale_InternalObservations).MaximumLength(1000).WithMessage(Resource.MaxStringLength + "1000");
                RuleFor(r => r.ProjectSale_Terms).MaximumLength(1000).WithMessage(Resource.MaxStringLength + "1000");
                RuleFor(r => r.PiL_Observations).MaximumLength(1000).WithMessage(Resource.MaxStringLength + "1000");
                RuleFor(r => r.LST_SaleProjectVM).NotNull().WithMessage(Resource.AddAtLeastOneArticle);
                RuleForEach(r => r.LST_SaleProjectVM).SetValidator(new PickingListProjectValidator());

                When(r => r.Retention, () =>
                {
                    RuleFor(a => a.TaxeId).NotEmpty().WithMessage(Resource.Required);
                });
            });

            When(m => m.Sys_TypeSaleId == (int)EnumTypeSales.ManifiestoSalida, () =>
            {
                RuleFor(r => r.Lst_PickingListItem).NotNull().WithMessage(Resource.AddAtLeastOneArticle);

                When(r => r.Lst_PickingListItem.Where(w=> w !=null).Count() > 0, () =>
                {
                    RuleFor(a => a.Lst_PickingListItem).Must(AddOneItem).WithMessage(Resource.YouMustAddOneArticle);
                });

            });

        }

        public bool AddOneItem(IEnumerable<PickingListItemVM> Items)
        {
            return Items.Any(a => a.LstItemManifiesto?.Count() > 0);
        }
    }



   
}