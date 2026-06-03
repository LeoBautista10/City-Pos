
using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Credit;
namespace ITNS.ERP.Web.Validations.Credit
{
	public class CreFoliosAutorizacionVMValidator : AbstractValidator<CreFoliosAutorizacionVM>
	{
		public CreFoliosAutorizacionVMValidator()
		{
			RuleFor(r => r.Tipo).NotEmpty().WithMessage(Resource.Required);


		}
	}
}
