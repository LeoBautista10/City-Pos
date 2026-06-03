using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Credit;
namespace ITNS.ERP.Web.Validations.Credit
{
public class CreDispositivoVMValidator : AbstractValidator<CreDispositivoVM>
{
 public CreDispositivoVMValidator(){
	RuleFor(r => r.Propiedad).NotEmpty().WithMessage(Resource.Required);
	
	RuleFor(r => r.EstatusBloqueo).NotEmpty().WithMessage(Resource.Required);
	
	RuleFor(r => r.TipoCel).NotEmpty().WithMessage(Resource.Required);
	
	RuleFor(r => r.IMEI1).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.IMEI1).Length(0, 50).WithMessage(Resource.MaxStringLength + "50");
	RuleFor(r => r.IMEI2).MaximumLength(50).WithMessage(Resource.MaxStringLength + "50");
	RuleFor(r => r.NumSerie).MaximumLength(50).WithMessage(Resource.MaxStringLength + "50");
	RuleFor(r => r.CelCapacidad).MaximumLength(50).WithMessage(Resource.MaxStringLength + "50");
	RuleFor(r => r.CelColor).MaximumLength(50).WithMessage(Resource.MaxStringLength + "50");
	RuleFor(r => r.CelMarca).MaximumLength(50).WithMessage(Resource.MaxStringLength + "50");
	RuleFor(r => r.CelModelo).MaximumLength(50).WithMessage(Resource.MaxStringLength + "50");
	RuleFor(r => r.CelCapacidad).MaximumLength(50).WithMessage(Resource.MaxStringLength + "50");
	RuleFor(r => r.Estatus).NotEmpty().WithMessage(Resource.Required);
	

}
}}
