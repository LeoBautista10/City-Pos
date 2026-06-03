using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class UnitOfMeasureConversionByItemVMValidator: AbstractValidator<UnitOfMeasureConversionByItemVM>
    {
        public UnitOfMeasureConversionByItemVMValidator()
        {
            RuleFor(r => r.ItemId).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.UM_BaseId).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.UM_ConvertId).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.Equivalent).NotNull().WithMessage(Resource.Required)
                                      .GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");
            RuleFor(r => r.UM_BaseId_1).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.UM_ConvertId_1).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.Equivalent_1).NotNull().WithMessage(Resource.Required)
                                      .GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");
        }
    }
}