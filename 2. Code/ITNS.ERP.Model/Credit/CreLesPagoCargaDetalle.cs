using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreLesPagoCargaDetalle : CommonTableTrackingWithId
    {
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
		public string ResultadoProcesoFacturacion { get; set; }

		public int CreLesPagoCargaId_FK { get; set; }
		public virtual CreLesPagoCarga LesPagoCarga { get; set; }

	}

}
