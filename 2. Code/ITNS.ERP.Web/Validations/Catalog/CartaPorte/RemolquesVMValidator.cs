using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog.CartaPorte;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog.CartaPorte
{
    public class RemolquesVMValidator : AbstractValidator<ViewModels.Catalog.CartaPorte.RemolquesVM>
    {

        public RemolquesVMValidator()
        {
            RuleFor(r => r.Sys_SubTipoRemolqueId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.Placa).MaximumLength(10).WithMessage(Resource.MaxStringLength + "10");

            RuleFor(r => r.Placa).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.Description).MaximumLength(300).WithMessage(Resource.MaxStringLength + "300");

            RuleFor(r => r.Active).NotEmpty().WithMessage(Resource.Required);

        }


    }
}