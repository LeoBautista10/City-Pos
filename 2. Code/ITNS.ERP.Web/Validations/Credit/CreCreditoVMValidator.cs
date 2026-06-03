using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Credit;
namespace ITNS.ERP.Web.Validations.Credit
{
public class CreCreditoVMValidator : AbstractValidator<CreCreditoVM>
{
 public CreCreditoVMValidator(){
	RuleFor(r => r.NombreProducto).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.NombreProducto).Length(0, 100).WithMessage(Resource.MaxStringLength + "100");
	RuleFor(r => r.DescripcionProducto).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.DescripcionProducto).Length(0, 500).WithMessage(Resource.MaxStringLength + "500");
	RuleFor(r => r.MontoMaximoCredito).NotEmpty().WithMessage(Resource.Required);
	
	RuleFor(r => r.CalifBuroCredito).NotEmpty().WithMessage(Resource.Required);
	
	RuleFor(r => r.InteresOrdinarioAnual).NotEmpty().WithMessage(Resource.Required);
	
	RuleFor(r => r.DiasFraude).NotEmpty().WithMessage(Resource.Required);
	
	RuleFor(r => r.DiasGracia).NotEmpty().WithMessage(Resource.Required);
	
	RuleFor(r => r.SemanasPlazo).NotEmpty().WithMessage(Resource.Required);
	
	RuleFor(r => r.TipoCredito).NotEmpty().WithMessage(Resource.Required);
	
	RuleFor(r => r.ReactivacionLinea).NotEmpty().WithMessage(Resource.Required);
	
	RuleFor(r => r.TotalCredito).NotEmpty().WithMessage(Resource.Required);
	
	RuleFor(r => r.TotalCapital).NotEmpty().WithMessage(Resource.Required);
	
	RuleFor(r => r.TotalIntereses).NotEmpty().WithMessage(Resource.Required);
	
	RuleFor(r => r.CapitalPagado).NotEmpty().WithMessage(Resource.Required);
	
	RuleFor(r => r.InteresPagado).NotEmpty().WithMessage(Resource.Required);
	
	RuleFor(r => r.PathFotoEntrega).NotEmpty().WithMessage(Resource.Required);
	RuleFor(r => r.PathFotoEntrega).Length(0, 500).WithMessage(Resource.MaxStringLength + "500");
	RuleFor(r => r.EnganchePagado).NotEmpty().WithMessage(Resource.Required);
	
	RuleFor(r => r.Activo).NotEmpty().WithMessage(Resource.Required);
	

}
}}
