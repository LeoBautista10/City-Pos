using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Credit;
namespace ITNS.ERP.Web.Validations.Credit
{
public class CreCelFotosVMValidator : AbstractValidator<CreCelFotosVM>
{
 public CreCelFotosVMValidator(){
	RuleFor(r => r.Nombre).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.Nombre).Length(0, 500).WithMessage(Resource.MaxStringLength + "500");
	RuleFor(r => r.FotoPath).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.FotoPath).Length(0, 500).WithMessage(Resource.MaxStringLength + "500");
	RuleFor(r => r.Activo).NotEmpty().WithMessage(Resource.Required);
	

}
}}
