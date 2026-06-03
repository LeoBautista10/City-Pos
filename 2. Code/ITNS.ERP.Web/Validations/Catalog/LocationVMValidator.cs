using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class LocationVMValidator : AbstractValidator<LocationVM>
    {
        public LocationVMValidator() 
        {
            RuleFor(a => a.Code).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.Code).MaximumLength(20).WithMessage(Resource.MaxStringLength + " 20");
            RuleFor(a => a.Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.Name).MaximumLength(120).WithMessage(Resource.MaxStringLength + " 120");
            RuleFor(a => a.Warehouse_MP_Id).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.Warehouse_PT_Id).NotEmpty().WithMessage(Resource.Required);

            RuleFor(a => a.Description).MaximumLength(300).WithMessage(Resource.MaxStringLength + " 300");


        }

    }
}