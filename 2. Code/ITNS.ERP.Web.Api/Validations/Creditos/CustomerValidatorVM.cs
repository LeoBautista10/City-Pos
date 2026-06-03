using FluentValidation;
using ITNS.ERP.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.Validations.Creditos
{
    public class CustomerValidatorVM : AbstractValidator<ViewModels.Creditos.CustomerVM>
    {
        public CustomerValidatorVM()
        {
            RuleFor(a => a.name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.name).MaximumLength(150).WithMessage(Resource.MaxStringLength + "150");
            RuleFor(a => a.lastname).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.lastname).MaximumLength(150).WithMessage(Resource.MaxStringLength + "150");
            RuleFor(a => a.mothers_lastname).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.mothers_lastname).MaximumLength(150).WithMessage(Resource.MaxStringLength + "150");
            RuleFor(a => a.birth_date).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.street_1).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.street_1).MaximumLength(100).WithMessage(Resource.MaxStringLength + "100");
            RuleFor(a => a.street_2).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.street_2).MaximumLength(100).WithMessage(Resource.MaxStringLength + "100");
            RuleFor(a => a.city).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.city).MaximumLength(100).WithMessage(Resource.MaxStringLength + "100");
            RuleFor(a => a.email).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.email).MaximumLength(100).WithMessage(Resource.MaxStringLength + "100");
            RuleFor(a => a.cellphone_number).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.cellphone_number).MaximumLength(20).WithMessage(Resource.MaxStringLength + "20");
            RuleFor(a => a.curp).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.curp).MaximumLength(50).WithMessage(Resource.MaxStringLength + "50");
            RuleFor(a => a.ine).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.ine).MaximumLength(50).WithMessage(Resource.MaxStringLength + "50");
        }
    }
}