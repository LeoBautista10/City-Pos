using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Service.Folios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Service
{
    public class Folio_BreathalysersVMValidator: AbstractValidator<BreathalysersVM>
    {
        public Folio_BreathalysersVMValidator()
        {
           // RuleFor(r => r.Status).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.NoSerie).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.NoSerie).MaximumLength(120).WithMessage(Resource.MaxStringLength+" "+120);
            RuleFor(r => r.Model).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Model).MaximumLength(120).WithMessage(Resource.MaxStringLength + " " + 120);
            RuleFor(r => r.WarehouseLotItemId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.DischargeDate).NotEmpty().WithMessage(Resource.Required);
            //RuleFor(r => r.ReleaseDate).NotEmpty().WithMessage(Resource.Required);

            
        }
    }
}