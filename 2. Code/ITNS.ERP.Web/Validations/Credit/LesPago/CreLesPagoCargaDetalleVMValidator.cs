using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Credit;
namespace ITNS.ERP.Web.Validations.Credit
{
    public class CreLesPagoCargaDetalleVMValidator : AbstractValidator<CreLesPagoCargaDetalleVM>
    {
        public CreLesPagoCargaDetalleVMValidator() {
            RuleFor(r => r.NumeroPedido).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.TiempoPedido).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.NombreCliente).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Estado).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Ciudad).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Colonia).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.CodigoPostal).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.DiasRetraso).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Imei).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.IdDispositivo).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.CantidadVencida).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PlazosPagados).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.MontoPagado).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.ImporteDeuda).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.DeudaPendiente).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.NumeroTelefonoAntiguo).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.NumeroTelefonoActual).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.SegundoContacto).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.NumeroTelefonoSegundoContacto).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.MarcaCelular).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.ModeloCelular).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrecioConIva).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrimerPagoCelular).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.MontoFinanciado).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PlanDePagoMontoAdeudado).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.MontoAdeudado).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.NombreTienda).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.EmpleadoVentas).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.CorreoCliente).NotEmpty().WithMessage(Resource.Required);
        }
    }
}
