using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class StateVMValidator : AbstractValidator<StateVM>
    {
        public StateVMValidator()
        {
            RuleFor(r => r.CountryID).NotEmpty()
              .WithMessage(Resource.Required);

            RuleFor(r => r.Code).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Code).Length(0, 10).WithMessage(Resource.MaxStringLength + "10");

            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Name).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.Abbreviated).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Abbreviated).Length(0, 12).WithMessage(Resource.MaxStringLength + "12");


            RuleFor(r => r.CustomsCode).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.CustomsCode).Length(0, 5).WithMessage(Resource.MaxStringLength + "5");


        }
    }
}