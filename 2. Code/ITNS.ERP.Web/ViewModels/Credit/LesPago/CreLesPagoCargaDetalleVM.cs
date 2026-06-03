using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
	public class CreLesPagoCargaDetalleVM : IValidatableObject
	{
		public int Id { get; set; }

		public int CreLesPagoCargaId_FK { get; set; }
		public string PathFactura { get; set; }
		public string PathFacturaCfdi { get; set; }
		public string NumeroPedido { get; set; }
		public DateTime TiempoPedido { get; set; }
		public string NombreCliente { get; set; }
		public string Estado { get; set; }
		public string Ciudad { get; set; }
		public string Colonia { get; set; }
		public string CodigoPostal { get; set; }
		public int DiasRetraso { get; set; }
		public string Imei { get; set; }
		public string IdDispositivo { get; set; }
		public decimal CantidadVencida { get; set; }
		public int PlazosPagados { get; set; }
		public decimal MontoPagado { get; set; }
		public decimal ImporteDeuda { get; set; }
		public decimal DeudaPendiente { get; set; }
		public string NumeroTelefonoAntiguo { get; set; }
		public string NumeroTelefonoActual { get; set; }
		public string SegundoContacto { get; set; }
		public string NumeroTelefonoSegundoContacto { get; set; }
		public string MarcaCelular { get; set; }
		public string ModeloCelular { get; set; }
		public decimal PrecioConIva { get; set; }
		public decimal PrimerPagoCelular { get; set; }
		public decimal MontoFinanciado { get; set; }
		public decimal PlanDePagoMontoAdeudado { get; set; }
		public decimal MontoAdeudado { get; set; }
		public string NombreTienda { get; set; }
		public string EmpleadoVentas { get; set; }
		public string CorreoCliente { get; set; }
		public string ResultadoProcesoFacturacion { get; set; } = string.Empty;

		public int Created_User { get; set; }
		public DateTime Created_Date { get; set; }
		public int? Modified_User { get; set; }
		public DateTime? Modified_Date { get; set; }

		public LesPagoTipoOperacion TipoOperacion { get; set; }

		public CreLesPagoCargaDetalleVM() { }

		public CreLesPagoCargaDetalleVM(CreLesPagoCargaDetalle m) {
			Id = m.Id;
			PathFactura = m.PathFactura;
			PathFacturaCfdi = m.PathFactura;
			NumeroPedido = m.NumeroPedido;
			TiempoPedido = m.TiempoPedido;
			NombreCliente = m.NombreCliente;
			Estado = m.Estado;
			Ciudad = m.Ciudad;
			Colonia = m.Colonia;
			CodigoPostal = m.CodigoPostal;
			DiasRetraso = m.DiasRetraso;
			Imei = m.Imei;
			IdDispositivo = m.IdDispositivo;
			CantidadVencida = m.CantidadVencida;
			PlazosPagados = m.PlazosPagados;
			MontoPagado = m.MontoPagado;
			ImporteDeuda = m.ImporteDeuda;
			DeudaPendiente = m.DeudaPendiente;
			NumeroTelefonoAntiguo = m.NumeroTelefonoAntiguo;
			NumeroTelefonoActual = m.NumeroTelefonoActual;
			SegundoContacto = m.SegundoContacto;
			NumeroTelefonoSegundoContacto = m.NumeroTelefonoSegundoContacto;
			MarcaCelular = m.MarcaCelular;
			ModeloCelular = m.ModeloCelular;
			PrecioConIva = m.PrecioConIva;
			PrimerPagoCelular = m.PrimerPagoCelular;
			MontoFinanciado = m.MontoFinanciado;
			PlanDePagoMontoAdeudado = m.PlanDePagoMontoAdeudado;
			MontoAdeudado = m.MontoAdeudado;
			NombreTienda = m.NombreTienda;
			EmpleadoVentas = m.EmpleadoVentas;
			CorreoCliente = m.CorreoCliente;
			if (m.ResultadoProcesoFacturacion != null)
            {
				ResultadoProcesoFacturacion = m.ResultadoProcesoFacturacion;
			}
			TipoOperacion = m.LesPagoCarga.TipoOperacion;
		}

		public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new CreLesPagoCargaDetalleVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }

}
