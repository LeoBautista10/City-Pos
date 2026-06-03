using System;
using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class UnitOfMeasureConversionVMValidator : AbstractValidator<ViewModels.Catalog.UnitOfMeasureConversionVM>
    {
        public UnitOfMeasureConversionVMValidator()
        {
            RuleFor(r => r.Equivalent).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Equivalent).GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");
            RuleFor(r => r.UnitOfMeasureIdBase).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.ConvertaUnitOfMeasureId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Active).NotEmpty().WithMessage(Resource.Required);
        }

        
    }
}