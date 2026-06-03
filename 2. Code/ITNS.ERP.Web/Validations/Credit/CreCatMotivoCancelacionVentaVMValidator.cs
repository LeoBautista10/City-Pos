using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Credit;
namespace ITNS.ERP.Web.Validations.Credit
{
	public class CreCatMotivoCancelacionVentaVMValidator : AbstractValidator<CreCatMotivoCancelacionVentaVM>
	{
		 public CreCatMotivoCancelacionVentaVMValidator(){
			RuleFor(r => r.Code).NotEmpty().WithMessage(Resource.Required);
			RuleFor(r => r.CausaCancelacion).NotEmpty().WithMessage(Resource.Required);
		}
	}
}
