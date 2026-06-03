using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Credit;
namespace ITNS.ERP.Web.Validations.Credit
{
public class CreTipoProductoVMValidator : AbstractValidator<CreTipoProductoVM>
{
 public CreTipoProductoVMValidator(){
	RuleFor(r => r.Codigo).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.Codigo).Length(0, 25).WithMessage(Resource.MaxStringLength + "25");
	RuleFor(r => r.Nombre).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.Nombre).Length(0, 100).WithMessage(Resource.MaxStringLength + "100");
	RuleFor(r => r.Descripcion).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.Descripcion).Length(0, 100).WithMessage(Resource.MaxStringLength + "255");

}
}}
