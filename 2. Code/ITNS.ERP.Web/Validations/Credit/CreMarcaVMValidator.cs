using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Credit;
namespace ITNS.ERP.Web.Validations.Credit
{
	public class CreMarcaVMValidator : AbstractValidator<CreMarcaVM>
	{
		 public CreMarcaVMValidator(){
			RuleFor(r => r.Nombre).NotEmpty().WithMessage(Resource.Required);
		}
	}
}
