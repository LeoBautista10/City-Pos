using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Credit;
namespace ITNS.ERP.Web.Validations.Credit
{
public class CreCelularEvaluacionVMValidator : AbstractValidator<CreCelularEvaluacionVM>
{
 public CreCelularEvaluacionVMValidator(){
	RuleFor(r => r.Nombre).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.Nombre).Length(0, 500).WithMessage(Resource.MaxStringLength + "500");
	RuleFor(r => r.Reduccion).NotEmpty().WithMessage(Resource.Required);
	
	RuleFor(r => r.Activo).NotEmpty().WithMessage(Resource.Required);
	

}
}}
