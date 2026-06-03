using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Credit;
namespace ITNS.ERP.Web.Validations.Credit
{
public class CreComprobantesVMValidator : AbstractValidator<CreComprobantesVM>
{
 public CreComprobantesVMValidator(){
	RuleFor(r => r.ImagePath).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.ImagePath).Length(0, 500).WithMessage(Resource.MaxStringLength + "500");
	RuleFor(r => r.Vigencia).NotEmpty().WithMessage(Resource.Required);
	
	RuleFor(r => r.Activo).NotEmpty().WithMessage(Resource.Required);
	

}
}}
