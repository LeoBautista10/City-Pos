using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Admin;

namespace ITNS.ERP.Web.Validations.Admin
{
    public class NotificationTemplateVMValidator : AbstractValidator<NotificationTemplateVM>
    {
        public NotificationTemplateVMValidator()
        {
            RuleFor(r => r.Template).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Template).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.Description).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Description).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");

            RuleFor(r => r.Subject).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Subject).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.SpanishLegend).Length(0, 100).WithMessage(Resource.MaxStringLength + " 100");
            RuleFor(r => r.EnglishLegend).Length(0, 100).WithMessage(Resource.MaxStringLength + " 100");

            RuleFor(r => r.Body).NotEmpty().WithMessage(Resource.Required);
        }
    }
}