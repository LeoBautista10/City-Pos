using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class CustomerBillToVMValidator : AbstractValidator<CustomerBillToVM>
    {
        public CustomerBillToVMValidator()
        {
            //RuleFor(r => r.RFC).NotEmpty()
            //  .WithMessage(Resource.Required);
            //RuleFor(r => r.RFC).Length(12, 13)
            //    .WithMessage(Resource.Size + " " + Resource.RFC + " " + Resource.Invalid);

            RuleFor(r => r.LegalName).NotEmpty()
                .WithMessage(Resource.Required);
            //RuleFor(r => r.LegalName).Length(0, 120)
            //    .WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.Cat_CountryId).NotEmpty()
                .WithMessage(Resource.Required);

            RuleFor(r => r.Cat_StateId).NotEmpty()
                .WithMessage(Resource.Required);

            RuleFor(r => r.Cat_CityId).NotEmpty()
                .WithMessage(Resource.Required);

            RuleFor(r => r.Street).NotEmpty()
                .WithMessage(Resource.Required);
            RuleFor(r => r.Street).Length(0, 120)
                .WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.OutdoorNumber).NotEmpty()
                .WithMessage(Resource.Required);
            RuleFor(r => r.OutdoorNumber).Length(0, 10)
                .WithMessage(Resource.MaxStringLength + "10");

            RuleFor(r => r.InteriorNumber).Length(0, 10)
                .WithMessage(Resource.MaxStringLength + "10");

            RuleFor(r => r.ReferenceStreet).Length(0, 120)
                .WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.Colony).NotEmpty()
                .WithMessage(Resource.Required);
            RuleFor(r => r.Colony).Length(0, 120)
                .WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.PostalCode).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PostalCode).MinimumLength(2).WithMessage(Resource.MinStringLength+" 2");
            RuleFor(r => r.PostalCode).MaximumLength(10).WithMessage(Resource.MaxStringLength+" 10");
            //RuleFor(p => p.PostalCode).GreaterThanOrEqualTo(10000)
            //    .WithMessage(Resource.GreaterThanOrEqualTo + "10000");
            //RuleFor(p => p.PostalCode).LessThanOrEqualTo(99999)
            //    .WithMessage(Resource.LessThanOrEqualTo + "99999");
        }
    }
}