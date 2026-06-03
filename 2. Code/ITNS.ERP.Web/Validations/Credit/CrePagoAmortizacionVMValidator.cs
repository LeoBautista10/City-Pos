using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Credit;
namespace ITNS.ERP.Web.Validations.Credit
{
public class CrePagoAmortizacionVMValidator : AbstractValidator<CrePagoAmortizacionVM>
{
 public CrePagoAmortizacionVMValidator(){
	RuleFor(r => r.FechaPago).NotEmpty().WithMessage(Resource.Required);
	
	RuleFor(r => r.MontoPago).NotEmpty().WithMessage(Resource.Required);
	
	RuleFor(r => r.CanalPago).NotEmpty().WithMessage(Resource.Required);
	

}
}}
