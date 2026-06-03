using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Credit;
namespace ITNS.ERP.Web.Validations.Credit
{
	public class CreBuroInternoPersonaVMValidator : AbstractValidator<CreBuroInternoPersonaVM>
	{
		public CreBuroInternoPersonaVMValidator()
		{
			RuleFor(r => r.Ingreso).NotEmpty().WithMessage(Resource.Required);

			RuleFor(r => r.TipoBloqueo).NotEmpty().WithMessage(Resource.Required);

			RuleFor(r => r.EstatusBuro).NotEmpty().WithMessage(Resource.Required);

			RuleFor(r => r.UserIngreso).NotEmpty().WithMessage(Resource.Required);

			RuleFor(r => r.ComentarioIngreso).NotEmpty().WithMessage(Resource.Required);
			RuleFor(r => r.ComentarioIngreso).Length(0, 100).WithMessage(Resource.MaxStringLength + "100");
			RuleFor(r => r.ComentarioLiberacion).MaximumLength(100).WithMessage(Resource.MaxStringLength + "100");

		}
	}
}