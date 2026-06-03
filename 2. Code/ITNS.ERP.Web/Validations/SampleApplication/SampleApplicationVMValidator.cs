using FluentValidation;
using ITNS.ERP.Web.ViewModels.SampleApplication;

namespace ITNS.ERP.Web.Validations.SampleApplication
{
    public class SampleApplicationVMValidator : AbstractValidator<SampleApplicationVM>
    {
        public SampleApplicationVMValidator()
        {
            RuleFor(r => r.Engineer).SetValidator(new EngineerVMValidator());
        }
    }
}