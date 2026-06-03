using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog.CartaPorte;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog.CartaPorte
{
    public class AutoTransporteVMValidator : AbstractValidator<AutoTransporteVM>
    {
        public AutoTransporteVMValidator()
        {
            RuleFor(r => r.Sys_SAT_CPorte_TipoPermisoId).NotEmpty().WithMessage(Resource.Required);

            //RuleFor(r => r.NumPermiso).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.NumPermiso).MaximumLength(50).WithMessage(Resource.MaxStringLength + "50");

            RuleFor(r => r.Description).MaximumLength(300).WithMessage(Resource.MaxStringLength + "300");

            RuleFor(r => r.Active).NotEmpty().WithMessage(Resource.Required);
        }
    }
}