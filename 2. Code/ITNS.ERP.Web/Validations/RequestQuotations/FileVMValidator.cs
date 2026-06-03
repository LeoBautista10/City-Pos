using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.RequestQuotations;

namespace ITNS.ERP.Web.Validations.RequestQuotations
{
    public class FileVMValidator : AbstractValidator<RQ_FileVM>
    {
        public FileVMValidator()
        {
            RuleFor(r => r.Department).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Name).MaximumLength(60).WithMessage(Resource.MaxStringLength + "60");           
        }
    }
}