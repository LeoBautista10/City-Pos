using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Credito
{
    public class dtoDatosCredito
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

		public dtoDatosCredito()
        {
            
        }

		public dtoDatosCredito(CreCredito m)
		{
			CreditoId = m.Id;
			Correo = m.Cliente?.Email;
			Telefono = m.Cliente?.Telefono;
			NombreCliente = string.Format("{0} {1} {2}", m.Cliente?.Nombre, m.Cliente?.ApPaterno, m.Cliente?.ApMaterno).ToUpper();
			PorcentajeEnganche = m.Producto == null ? 0 : m.Producto.Enganche;
			Enganche = 0;
			SemanasPlazo = m.SemanasPlazo;
			MontoPreAutorizado = m.MontoPreAutorizado;
			ProductoCredito = m.Producto == null ? null : m.Producto.DescripcionProducto;
			OrigenCredito = m.OrigenCredito.ToString();
			SocioId_FK = m.SocioId;

		}


	}
}
