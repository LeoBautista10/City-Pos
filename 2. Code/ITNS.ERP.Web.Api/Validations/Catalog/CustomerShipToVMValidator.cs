using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.Api.ViewModels.Catalogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.Validations.Catalog
{
    public class CustomerShipToVMValidator : AbstractValidator<CustomerShipToVM>
    {
        public CustomerShipToVMValidator()
        {
            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Name).MaximumLength(120).WithMessage(Resource.MaxStringLength + " 120");

            RuleFor(r => r.Street).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Street).MaximumLength(120).WithMessage(Resource.MaxStringLength + " 120");
            RuleFor(r => r.OutdoorNumber).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.OutdoorNumber).MaximumLength(15).WithMessage(Resource.MaxStringLength + " 15");
            RuleFor(r => r.InteriorNumber).MaximumLength(15).WithMessage(Resource.MaxStringLength + " 15");

            RuleFor(r => r.ReferenceStreet).MaximumLength(300).WithMessage(Resource.MaxStringLength + " 300");

            RuleFor(r => r.Colony).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Colony).MaximumLength(120).WithMessage(Resource.MaxStringLength + " 120");

            RuleFor(r => r.PostalCode).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PostalCode).MaximumLength(10).WithMessage(Resource.MaxStringLength+" 10");

            RuleFor(r => r.State).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.State).MaximumLength(50).WithMessage(Resource.MaxStringLength + " 50");

            RuleFor(r => r.City).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.City).MaximumLength(50).WithMessage(Resource.MaxStringLength + " 50");
            
            RuleFor(r => r.Phones).MaximumLength(120).WithMessage(Resource.MaxStringLength + " 120");


        }
    }
}