using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Credit;
namespace ITNS.ERP.Web.Validations.Credit
{
public class CreConsultaBuroVMValidator : AbstractValidator<CreConsultaBuroVM>
{
 public CreConsultaBuroVMValidator(){
	RuleFor(r => r.FechaConsulta).NotEmpty().WithMessage(Resource.Required);
	
	RuleFor(r => r.FechaFinVigencia).NotEmpty().WithMessage(Resource.Required);
	
	RuleFor(r => r.Calificacion).NotEmpty().WithMessage(Resource.Required);
	
	RuleFor(r => r.Activo).NotEmpty().WithMessage(Resource.Required);
	

}
}}
