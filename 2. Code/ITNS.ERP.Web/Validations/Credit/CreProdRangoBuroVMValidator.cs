using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Credit;
namespace ITNS.ERP.Web.Validations.Credit
{
public class CreProdRangoBuroVMValidator : AbstractValidator<CreRangoBuroVM>
{
 public CreProdRangoBuroVMValidator(){
	RuleFor(r => r.Nombre).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.Nombre).Length(0, 100).WithMessage(Resource.MaxStringLength + "100");
	RuleFor(r => r.CalifMin).NotEmpty().WithMessage(Resource.Required);
	
	RuleFor(r => r.CalifMax).NotEmpty().WithMessage(Resource.Required);
	
	RuleFor(r => r.MaxCredito).NotEmpty().WithMessage(Resource.Required);

	RuleFor(r => r.Profit).NotEmpty().WithMessage(Resource.Required);
	

}
}}
