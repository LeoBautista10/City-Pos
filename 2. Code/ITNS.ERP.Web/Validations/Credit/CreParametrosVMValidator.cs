using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Credit;
namespace ITNS.ERP.Web.Validations.Credit
{
public class CreParametrosVMValidator : AbstractValidator<CreParametrosVM>
{
 public CreParametrosVMValidator(){
	RuleFor(r => r.Nombre).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.Nombre).Length(0, 100).WithMessage(Resource.MaxStringLength + "100");
	RuleFor(r => r.Descripcion).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.Descripcion).Length(0, 100).WithMessage(Resource.MaxStringLength + "100");
	RuleFor(r => r.Valor).NotEmpty().WithMessage(Resource.Required);
	
	

}
}}
