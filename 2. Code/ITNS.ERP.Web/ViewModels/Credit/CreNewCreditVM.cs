using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
	public class CreNewCreditVM 
	{
		public int Id { get; set; }	
		public string NombreCliente { get; set; }
		public string TipoCredito { get; set; }
		public string TipoAdquisicion { get; set; }
		public string FechaAprobacion { get; set; }
		public string FechaVigencia { get; set; }
		public string MontoPreAutorizado { get; set; }
		public string Correo { get; set; }
		public string Errores { get; set; }
		public CreNewCreditVM() { }
		public CreNewCreditVM(CreCredito m) 
		{
			this.Id = m.Id;
			this.FechaAprobacion = m.Created_Date.ToString("dd/MM/yyyy");
			this.FechaVigencia = m.FehaVigenciaPre.ToString("dd/MM/yyyy");
			this.TipoCredito = m.TipoCredito.ToString() + " (" + m.Producto.NombreProducto + ")";
			this.MontoPreAutorizado = m.MontoPreAutorizado.ToString("C");
			this.NombreCliente = string.Format("{0} {1} {2}", m.Cliente.Nombre?.ToString(), m.Cliente.ApPaterno?.ToString(), m.Cliente.ApMaterno?.ToString());
			this.Correo = m.Cliente.Email?.ToString();
		}

	}

}
