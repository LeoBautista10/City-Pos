using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog.Services
{
    public class TypeOfTransportVMValidator:AbstractValidator<TypeOfTransportVM>
    {
        public TypeOfTransportVMValidator()
        {
            RuleFor(r => r.Code).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Code).Length(0, 10).WithMessage(Resource.MaxStringLength + "10");
            RuleFor(r => r.Active).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.ReservationRequired).NotNull().WithMessage(Resource.Required);

            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Name).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");
            RuleFor(r => r.Description).MaximumLength(300).WithMessage(Resource.MaxStringLength + "300");
        }

    }
}