using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.SampleApplication;

namespace ITNS.ERP.Web.Validations.SampleApplication
{
    public class EngineerVMValidator : AbstractValidator<Sam_EngineerVM>
    {
        public EngineerVMValidator()
        {
            RuleFor(r => r.ProductNumber).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.ProductNumber).MaximumLength(120).WithMessage(Resource.MaxStringLength + " " + "120");

            RuleFor(r => r.NumberOfPieces).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.NumberOfPieces).GreaterThan(0).WithMessage(Resource.GreaterThanZero);

            RuleFor(r => r.TypeTappet).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.FullSelected).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.Observation).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Observation).MaximumLength(250).WithMessage(Resource.MaxStringLength + " "+ "250");

            RuleForEach(r => r.MaterialsId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.PresentationId).NotEmpty().WithMessage(Resource.Required);
            
            RuleFor(r => r.ArrangementId).NotEmpty().WithMessage(Resource.Required);
            
            RuleFor(r => r.PackagingId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.SpecialRequirements).MaximumLength(250).WithMessage(Resource.MaxStringLength + " "+ "250");
        }
    }
}