using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
	public class CreDatosCreditoVM 
	{
		public int CreditoId { get; set; }
		public string NombreCliente { get; set; }
		public string Correo { get; set; }
		public string Telefono { get; set; }
		public decimal PorcentajeEnganche { get; set; }
		public decimal Enganche { get; set; }
		public int SemanasPlazo { get; set; }
		public decimal MontoPreAutorizado { get; set; }
		public string ProductoCredito { get; set; }
		public string IMEI { get; set; }
		public int ArticuloId { get; set; }
		public int Candado { get; set; } = 0;
		public int CurrentCompanyId { get; set; } = 0;
		public decimal MontoCredito { get; set; }
		public string OrigenCredito { get; set; }
		public int? SocioId_FK { get; set; }
		public int ProductoCreditoId { get; set; }

		public CreDatosCreditoVM() { }

		public CreDatosCreditoVM(CreCredito m)
		{
			CreditoId = m.Id;
			Correo = m.Cliente?.Email;
			Telefono = m.Cliente?.Telefono;
			NombreCliente = string.Format("{0} {1} {2}", m.Cliente?.Nombre, m.Cliente?.ApPaterno, m.Cliente?.ApMaterno).ToUpper();
			PorcentajeEnganche = m.Producto.Enganche;
			Enganche = 0;
			SemanasPlazo = m.SemanasPlazo;
			MontoPreAutorizado = m.MontoPreAutorizado;
			ProductoCredito = m.Producto.NombreProducto;
			OrigenCredito = m.OrigenCredito.ToString();
			SocioId_FK = m.SocioId;
			ProductoCreditoId = m.Producto.Id;

		}

	}

}
