using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Credit;
namespace ITNS.ERP.Web.Validations.Credit
{
	public class CreCandadoVMValidator : AbstractValidator<CreCandadoVM>
	{
		 public CreCandadoVMValidator(){
			RuleFor(r => r.Nombre).NotEmpty().WithMessage(Resource.Required);
			RuleFor(r => r.Descripcion).NotEmpty().WithMessage(Resource.Required);
			RuleFor(r => r.SistemaOperativo).NotEmpty().WithMessage(Resource.Required);
			RuleFor(r => r.Vinculacion).NotEmpty().WithMessage(Resource.Required);
		}
	}
}
