using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Credit;
namespace ITNS.ERP.Web.Validations.Credit
{
public class CreLogLlamadasVMValidator : AbstractValidator<CreLogLlamadasVM>
{
 public CreLogLlamadasVMValidator(){
	RuleFor(r => r.PersonaContactada).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.PersonaContactada).Length(0, 200).WithMessage(Resource.MaxStringLength + "200");
	RuleFor(r => r.Comentarios).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.Comentarios).Length(0, 500).WithMessage(Resource.MaxStringLength + "500");
	RuleFor(r => r.CompromisoPago).NotEmpty().WithMessage(Resource.Required);
	

}
}}
