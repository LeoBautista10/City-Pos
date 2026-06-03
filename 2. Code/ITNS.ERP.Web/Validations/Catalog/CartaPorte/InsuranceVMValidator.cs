using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog.CartaPorte;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog.CartaPorte
{
    
    public class InsuranceVMValidator : AbstractValidator<InsuranceVM>
    {
        public InsuranceVMValidator()
        {
            RuleFor(r => r.AseguraCarga).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.AseguraCarga).MinimumLength(3).WithMessage(Resource.MinStringLength + " 3");
            RuleFor(r => r.AseguraCarga).MaximumLength(50).WithMessage(Resource.MinStringLength + " 50");
            RuleFor(r => r.PolizaCarga).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PolizaCarga).MinimumLength(3).WithMessage(Resource.MinStringLength + " 3");
            RuleFor(r => r.PolizaCarga).MaximumLength(30).WithMessage(Resource.MinStringLength + " 30");

            RuleFor(r => r.AseguraRespCivil).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.AseguraRespCivil).MinimumLength(3).WithMessage(Resource.MinStringLength + " 3");
            RuleFor(r => r.AseguraRespCivil).MaximumLength(50).WithMessage(Resource.MinStringLength + " 50");
            RuleFor(r => r.PolizaRespCivil).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PolizaRespCivil).MinimumLength(3).WithMessage(Resource.MinStringLength + " 3");
            RuleFor(r => r.PolizaRespCivil).MaximumLength(30).WithMessage(Resource.MinStringLength + " 30");


            //RuleFor(r => r.AseguraMedAmbiente).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.AseguraMedAmbiente).MinimumLength(3).WithMessage(Resource.MinStringLength + " 3");
            RuleFor(r => r.AseguraMedAmbiente).MaximumLength(50).WithMessage(Resource.MinStringLength + " 50");
            RuleFor(r => r.PolizaMedAmbiente).MinimumLength(3).WithMessage(Resource.MinStringLength + " 3");
            RuleFor(r => r.PolizaMedAmbiente).MaximumLength(30).WithMessage(Resource.MinStringLength + " 30");

            RuleFor(r => r.Active).NotEmpty().WithMessage(Resource.Required);
        }
    }
}