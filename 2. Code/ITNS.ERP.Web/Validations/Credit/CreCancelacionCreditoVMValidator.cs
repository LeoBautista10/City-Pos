using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Credit;
namespace ITNS.ERP.Web.Validations.Credit
{
	public class CreCancelacionCreditoVMValidator : AbstractValidator<CreCancelacionCreditoVM>
	{
		public CreCancelacionCreditoVMValidator()
		{
			RuleFor(r => r.ComentariosAprobador).MaximumLength(500).WithMessage(Resource.MaxStringLength + "500");
			RuleFor(r => r.MotivoCancelacion).NotEmpty().WithMessage(Resource.Required);
			RuleFor(r => r.MotivoCancelacion).Length(0, 500).WithMessage(Resource.MaxStringLength + "500");
			RuleFor(r => r.IMEI).NotEmpty().WithMessage(Resource.Required);
			RuleFor(r => r.IMEI).Length(0, 50).WithMessage(Resource.MaxStringLength + "50");
			RuleFor(r => r.INEBack).NotEmpty().WithMessage(Resource.Required);
			RuleFor(r => r.INEBack).Length(0, 500).WithMessage(Resource.MaxStringLength + "500");
			RuleFor(r => r.INEFront).NotEmpty().WithMessage(Resource.Required);
			RuleFor(r => r.INEFront).Length(0, 500).WithMessage(Resource.MaxStringLength + "500");

		}
	}
}
