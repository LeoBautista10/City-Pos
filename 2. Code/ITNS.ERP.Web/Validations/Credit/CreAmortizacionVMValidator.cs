using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Credit;
namespace ITNS.ERP.Web.Validations.Credit
{
public class CreAmortizacionVMValidator : AbstractValidator<CreAmortizacionVM>
{
 public CreAmortizacionVMValidator(){
	RuleFor(r => r.FechaVencim).NotEmpty().WithMessage(Resource.Required);
	
	RuleFor(r => r.MontoTotal).NotEmpty().WithMessage(Resource.Required);
	
	RuleFor(r => r.Capital).NotEmpty().WithMessage(Resource.Required);
	
	RuleFor(r => r.Intereses).NotEmpty().WithMessage(Resource.Required);
	
	RuleFor(r => r.FechaPago).NotEmpty().WithMessage(Resource.Required);
	
	RuleFor(r => r.Activo).NotEmpty().WithMessage(Resource.Required);
	

}
}}
