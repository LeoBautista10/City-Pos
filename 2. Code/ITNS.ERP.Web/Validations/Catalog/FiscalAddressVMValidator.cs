using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class FiscalAddressVMValidator : AbstractValidator<FiscalAddressVM>
    {
        public FiscalAddressVMValidator()
        {
            RuleFor(r => r.RFC).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.RFC).Length(0, 15).WithMessage(Resource.MaxStringLength + " 15");
            RuleFor(r => r.LegalName).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.LegalName).Length(0, 120).WithMessage(Resource.MaxStringLength + " 300");
            RuleFor(r => r.Cat_CountryId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Cat_StateId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Cat_CityId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Street).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.OutdoorNumber).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Colony).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PostalCode).NotEmpty().WithMessage(Resource.Required);
        }
    }
}