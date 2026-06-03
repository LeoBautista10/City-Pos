using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Credit;
namespace ITNS.ERP.Web.Validations.Credit
{
	public class CreProdPlazosVMValidator : AbstractValidator<CreProdPlazosVM>
	{
		 public CreProdPlazosVMValidator(){
			RuleFor(r => r.SemanasPlazo).NotEmpty().WithMessage(Resource.Required);
	
			//RuleFor(r => r.Activo).NotEmpty().WithMessage(Resource.Required);
	
			RuleFor(r => r.InteresOrdinarioAnual).NotEmpty().WithMessage(Resource.Required).GreaterThan(0);

		}
	}
}
