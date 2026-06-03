using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Credit;
namespace ITNS.ERP.Web.Validations.Credit
{
	public class CreBuroInternoCelularVMValidator : AbstractValidator<CreBuroInternoCelularVM>
	{
		public CreBuroInternoCelularVMValidator()
		{
			RuleFor(r => r.Tipo).NotEmpty().WithMessage(Resource.Required);
			RuleFor(r => r.Tipo).Length(0, 50).WithMessage(Resource.MaxStringLength + "50");
			RuleFor(r => r.Marca).NotEmpty().WithMessage(Resource.Required);
			RuleFor(r => r.Marca).Length(0, 50).WithMessage(Resource.MaxStringLength + "50");
			RuleFor(r => r.Modelo).NotEmpty().WithMessage(Resource.Required);
			RuleFor(r => r.Modelo).Length(0, 50).WithMessage(Resource.MaxStringLength + "50");
			RuleFor(r => r.IMEI1).NotEmpty().WithMessage(Resource.Required);
			RuleFor(r => r.IMEI1).Length(0, 50).WithMessage(Resource.MaxStringLength + "50");
			RuleFor(r => r.IMEI2).MaximumLength(50).WithMessage(Resource.MaxStringLength + "50");
			RuleFor(r => r.Ingreso).NotEmpty().WithMessage(Resource.Required);

			RuleFor(r => r.TipoBloqueo).NotEmpty().WithMessage(Resource.Required);

			RuleFor(r => r.EstatusBuro).NotEmpty().WithMessage(Resource.Required);

			RuleFor(r => r.UserIngreso).NotEmpty().WithMessage(Resource.Required);

			RuleFor(r => r.ComentarioIngreso).NotEmpty().WithMessage(Resource.Required);
			RuleFor(r => r.ComentarioIngreso).Length(0, 50).WithMessage(Resource.MaxStringLength + "50");
			RuleFor(r => r.ComentarioLiberacion).MaximumLength(50).WithMessage(Resource.MaxStringLength + "50");

		}
	}
}
