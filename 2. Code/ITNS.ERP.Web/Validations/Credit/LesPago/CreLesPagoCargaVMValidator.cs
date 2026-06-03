using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Credit;
namespace ITNS.ERP.Web.Validations.Credit
{
    public class CreLesPagoCargaVMValidator : AbstractValidator<CreLesPagoCargaVM>
    {
        public CreLesPagoCargaVMValidator() {
			RuleFor(r => r.TipoOperacion).NotEmpty().WithMessage(Resource.Required);
			RuleFor(r => r.Estatus).NotEmpty().WithMessage(Resource.Required);
			RuleFor(r => r.RegistrosTotales).NotEmpty().WithMessage(Resource.Required);
		}
	}
}
