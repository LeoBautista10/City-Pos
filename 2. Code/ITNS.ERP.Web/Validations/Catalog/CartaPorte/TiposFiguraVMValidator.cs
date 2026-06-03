using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog.CartaPorte;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog.CartaPorte
{
    public class TiposFiguraVMValidator : AbstractValidator<TiposFiguraVM>
    {
        public TiposFiguraVMValidator()
        {
            RuleFor(r => r.Sys_TipoFiguraId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.RFCFigura).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.RFCFigura).MaximumLength(15).WithMessage(Resource.MaxStringLength + "15");

            RuleFor(r => r.NumeroLiciencia).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.NumeroLiciencia).MaximumLength(30).WithMessage(Resource.MaxStringLength + "30");
            RuleFor(r => r.NombreFigura).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.NombreFigura).MaximumLength(60).WithMessage(Resource.MaxStringLength + "60");

            RuleFor(r => r.CityId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Street).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Street).MaximumLength(250).WithMessage(Resource.MaxStringLength + "250");
            RuleFor(r => r.OutdoorNumber).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.ReferenceStreet).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.ReferenceStreet).MaximumLength(250).WithMessage(Resource.MaxStringLength + "250");

            RuleFor(r => r.Colony).MaximumLength(250).WithMessage(Resource.MaxStringLength + "250");
            RuleFor(r => r.PostalCode).NotEmpty().WithMessage(Resource.Required);


            RuleFor(r => r.Active).NotEmpty().WithMessage(Resource.Required);
        }
    }
}