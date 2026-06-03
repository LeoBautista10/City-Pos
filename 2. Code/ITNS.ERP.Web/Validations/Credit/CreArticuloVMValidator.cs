using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Credit;
namespace ITNS.ERP.Web.Validations.Credit
{
	public class CreArticuloVMValidator : AbstractValidator<CreArticuloVM>
	{
		 public CreArticuloVMValidator(){
			RuleFor(r => r.Codigo).NotEmpty().WithMessage(Resource.Required);
			RuleFor(r => r.Modelo).NotEmpty().WithMessage(Resource.Required);
			RuleFor(r => r.TipoProductoId_FK).NotEmpty().WithMessage(Resource.Required);
			RuleFor(r => r.MarcaId_FK).NotEmpty().WithMessage(Resource.Required);
			RuleFor(r => r.SistemaOperativo).NotEmpty().WithMessage(Resource.Required);
			RuleFor(r => r.PrecioMinimo).NotEmpty().WithMessage(Resource.Required).GreaterThan(0);
			RuleFor(r => r.PrecioMaximo).NotEmpty().WithMessage(Resource.Required).GreaterThan(0);
			RuleFor(r => r.PrecioListaSugerido).NotEmpty().WithMessage(Resource.Required).GreaterThan(0);
			RuleFor(r => r.PorcentajeEnganche).NotEmpty().WithMessage(Resource.Required).GreaterThan(0);
		}
	}
}
