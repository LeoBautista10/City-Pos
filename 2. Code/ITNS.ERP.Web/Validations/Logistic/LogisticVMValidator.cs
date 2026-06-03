using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Logistic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations
{
    public class LogisticVMValidator : AbstractValidator<LogisticVM>
    {
        public LogisticVMValidator()
        {
            RuleFor(r => r.PurchaseOrderId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.TypeLogisticId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.CargoShipOriId).NotEmpty().WithMessage(Resource.Required).When(w=> w.TypeLogisticId==2);
            RuleFor(r => r.CargoShipDesId).NotEmpty().WithMessage(Resource.Required).When(w => w.TypeLogisticId == 2); 
            RuleFor(r => r.ETDDate).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.ETADate).NotEmpty().WithMessage(Resource.Required); 
            RuleFor(r => r.UserManagerId).NotEmpty().WithMessage(Resource.Required); 

        }

    }
}