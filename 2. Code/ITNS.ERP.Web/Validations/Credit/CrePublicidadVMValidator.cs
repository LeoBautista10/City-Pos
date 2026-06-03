using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Credit;
namespace ITNS.ERP.Web.Validations.Credit
{
public class CrePublicidadVMValidator : AbstractValidator<CrePublicidadVM>
{
 public CrePublicidadVMValidator(){
	RuleFor(r => r.Nombre).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.Nombre).Length(0, 100).WithMessage(Resource.MaxStringLength + "100");
	RuleFor(r => r.Descripcion).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.Descripcion).Length(0, 100).WithMessage(Resource.MaxStringLength + "100");
	RuleFor(r => r.Canal).NotEmpty().WithMessage(Resource.Required);
	
	RuleFor(r => r.FotoPath).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.FotoPath).Length(0, 500).WithMessage(Resource.MaxStringLength + "500");
	RuleFor(r => r.Activo).NotEmpty().WithMessage(Resource.Required);
	

}
}}
