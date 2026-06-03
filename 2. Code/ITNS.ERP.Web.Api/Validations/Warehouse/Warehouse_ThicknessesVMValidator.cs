using FluentValidation;
using ITNS.ERP.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.Validations.Warehouse
{
    public class Warehouse_ThicknessesVMValidator: AbstractValidator<ViewModels.Warehouse.Warehouse_ThicknessesVM>
    {
        public Warehouse_ThicknessesVMValidator()
        {
            RuleFor(a => a.DcW_DocumentWarehouseId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.WHS_WarehouseLotItemId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.Plates).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.PlatesToRead).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.ToleranceA).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.ToleranceB).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.MachineName).NotEmpty().WithMessage(Resource.Required);

            RuleFor(a => a.Lst_Warehouse_ThicknessesItem).NotNull().WithMessage(Resource.Required);

            RuleForEach(a => a.Lst_Warehouse_ThicknessesItem).SetValidator(new Warehouse_ThicknessesItemVMValidator());

        }
    }
}