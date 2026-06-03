using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Credit;
namespace ITNS.ERP.Web.Validations.Credit
{
    public class CreCanalPagoBancoVMValidator : AbstractValidator<CreCanalPagoBancoVM>
    {
         public CreCanalPagoBancoVMValidator(){

			RuleFor(r => r.EnumId_FK).NotEmpty().WithMessage(Resource.Required);
		}
	}
}
