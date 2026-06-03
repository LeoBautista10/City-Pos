using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class IndicatorsVMValidator : AbstractValidator<IndicatorsVM>
    {
        public IndicatorsVMValidator()
        {
            RuleFor(r => r.Code).NotEmpty()
             .WithMessage(Resource.Required);
            RuleFor(r => r.Code).Length(0, 10)
                .WithMessage(Resource.MaxStringLength + "10");
            RuleFor(r => r.Name).NotEmpty()
                .WithMessage(Resource.Required);
            RuleFor(r => r.Name).Length(0, 120)
                .WithMessage(Resource.MaxStringLength + "120");
            RuleFor(r => r.Description).Length(0, 300)
                .WithMessage(Resource.MaxStringLength + "300");
            RuleFor(r => r.UnitMeasurement).NotEmpty()
             .WithMessage(Resource.Required);
            RuleFor(r => r.UnitMeasurement).Length(0, 10)
                .WithMessage(Resource.MaxStringLength + "10");
            RuleFor(r => r.GreenValue).NotEmpty()
             .WithMessage(Resource.Required);
            RuleFor(r => r.GreenValue).GreaterThan(0)
                .WithMessage(Resource.GreaterThan + " 0");
            RuleFor(r => r.YellowValue).NotEmpty()
             .WithMessage(Resource.Required);
            RuleFor(r => r.YellowValue).GreaterThan(0)
                .WithMessage(Resource.GreaterThan + " 0");
            RuleFor(r => r.Active).NotNull()
                .WithMessage(Resource.Active);
            RuleFor(a => a.AreaId).NotEmpty()
                .WithMessage(Resource.Required);
        }
    }
}