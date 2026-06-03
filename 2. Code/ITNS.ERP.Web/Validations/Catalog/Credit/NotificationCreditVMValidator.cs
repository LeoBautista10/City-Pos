using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog.Credit
{
    public class NotificationCreditVMValidator : AbstractValidator<NotificationCreditVM>
    {

        public NotificationCreditVMValidator()
        {
            RuleFor(r => r.DiasVencidos).NotNull().WithMessage(Resource.Required);


            When(r => r.Email == true, () =>
            {
                RuleFor(r => r.TemplateEmail).NotNull().WithMessage(Resource.Required);
            });
            When(r => r.SMS == true, () =>
            {
                RuleFor(r => r.TemplateSMS).NotNull().WithMessage(Resource.Required);
            });

            When(r => r.Push == true, () =>
            {
                RuleFor(r => r.TemplatePush).NotNull().WithMessage(Resource.Required);
            });
            When(r => r.WhatsApp == true, () =>
            {
                RuleFor(r => r.TemplateWhatsApp).NotNull().WithMessage(Resource.Required);
            });


        }
        

    }
} 