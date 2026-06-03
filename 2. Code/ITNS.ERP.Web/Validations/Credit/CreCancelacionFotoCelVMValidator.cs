using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Credit;
namespace ITNS.ERP.Web.Validations.Credit
{
	public class CreCancelacionFotoCelVMValidator : AbstractValidator<CreCancelacionFotoCelVM>
	{
		public CreCancelacionFotoCelVMValidator()
		{
			RuleFor(r => r.Foto).NotEmpty().WithMessage(Resource.Required);
			RuleFor(r => r.Foto).Length(0, 500).WithMessage(Resource.MaxStringLength + "500");

		}
	}
}