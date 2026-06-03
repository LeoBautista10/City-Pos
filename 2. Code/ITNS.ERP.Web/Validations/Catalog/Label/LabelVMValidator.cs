using FluentValidation;
using ITNS.ERP.Localization; 
using ITNS.ERP.Web.ViewModels.Catalog;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class LabelVMValidator : AbstractValidator<LabelVM>
    {
        public LabelVMValidator()
        {
            RuleFor(r => r.Template).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Template).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.Description).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Description).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");

            RuleFor(r => r.Heigth).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Width).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.MarginX).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.MarginY).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.Body).NotEmpty().WithMessage(Resource.Required);
        }
    }
}