using FluentValidation;
using ITNS.ERP.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.Validations.Inventory
{
    public class InventoryItemsVMValidator: AbstractValidator<ViewModels.Inventory.InventoryItemsVM>
    {
        public InventoryItemsVMValidator()
        {
            RuleFor(r => r.ItemSku).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.ItemSku).MaximumLength(20).WithMessage(Resource.MaxStringLength + " 20");
            RuleFor(r => r.Description).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Description).MaximumLength(300).WithMessage(Resource.MaxStringLength + " 300");
            RuleFor(r => r.UMCode).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Lot).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.WarehouseCode).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.WarehouseCode).MaximumLength(20).WithMessage(Resource.MaxStringLength + " 20");
            RuleFor(r => r.Amount).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.Amount).GreaterThan(1).WithMessage(Resource.GreaterThan + " 1");
            RuleFor(r => r.SpecificCost).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.SpecificCost).GreaterThan(1).WithMessage(Resource.GreaterThan + " 1");
            RuleFor(r => r.IDZoho).MaximumLength(19).WithMessage(Resource.MaxStringLength + " 19");
            RuleFor(r => r.POFolio).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.POFolio).GreaterThan(0).WithMessage(Resource.GreaterThan+" 0");
            RuleFor(r => r.RFCProvider).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.RFCProvider).MaximumLength(25).WithMessage(Resource.MaxStringLength + " 25");
            RuleFor(r => r.ProviderName).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.RFCProvider).MaximumLength(120).WithMessage(Resource.MaxStringLength + " 120");

        }
    }
}