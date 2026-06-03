using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Credit;
namespace ITNS.ERP.Web.Validations.Credit
{
public class CreEvaluacionVMValidator : AbstractValidator<CreEvaluacionVM>
{
 public CreEvaluacionVMValidator(){
	RuleFor(r => r.Pregunta).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.Pregunta).Length(0, 500).WithMessage(Resource.MaxStringLength + "500");
	RuleFor(r => r.Reduccion).NotEmpty().WithMessage(Resource.Required);
	
	RuleFor(r => r.Evaluacion).NotEmpty().WithMessage(Resource.Required);
	

}
}}
