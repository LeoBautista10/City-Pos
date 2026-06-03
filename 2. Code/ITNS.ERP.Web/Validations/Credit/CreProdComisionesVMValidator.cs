using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Credit;
namespace ITNS.ERP.Web.Validations.Credit
{
public class CreProdComisionesVMValidator : AbstractValidator<CreProdComisionesVM>
{
 public CreProdComisionesVMValidator(){
	RuleFor(r => r.Nombre).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.Nombre).Length(0, 100).WithMessage(Resource.MaxStringLength + "100");
	RuleFor(r => r.Costo).NotEmpty().WithMessage(Resource.Required);
	
	RuleFor(r => r.Activo).NotEmpty().WithMessage(Resource.Required);
	

}
}}
