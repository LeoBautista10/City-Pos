using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Credit;
namespace ITNS.ERP.Web.Validations.Credit
{
public class CreComprobantesRelacionadosVMValidator : AbstractValidator<CreComprobantesRelacionadosVM>
{
 public CreComprobantesRelacionadosVMValidator(){
	RuleFor(r => r.ImagePath).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.ImagePath).Length(0, 500).WithMessage(Resource.MaxStringLength + "500");

}
}}
