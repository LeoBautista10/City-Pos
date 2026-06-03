using FluentValidation;
using ITNS.ERP.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.Validations.Warehouse
{
    public class Warehouse_ThicknessesItemVMValidator: AbstractValidator<ViewModels.Warehouse.Warehouse_ThicknessesItemVM>
    {
        public Warehouse_ThicknessesItemVMValidator()
        {
            RuleFor(a => a.Plate).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.Index).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.Reading_A).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.Reading_B).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.Reading_C).NotEmpty().WithMessage(Resource.Required);

        }
    }
}