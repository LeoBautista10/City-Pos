using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
	public class CreClienteNombreCurpTelefono
	{
		public int Id { get; set; }
		public string Nombre { get; set; }
		public string ApPaterno { get; set; }
		public string ApMaterno { get; set; }
		public string Telefono { get; set; }
		public string CURP { get; set; }
		public bool Activo { get; set; }


		public string NombreCompleto
		{
			get
			{
				return String.Format("{0} {1} {2}", this.Nombre, this.ApPaterno, this.ApMaterno);
			}
		}




		public CreClienteNombreCurpTelefono(CreCliente m)
		{
			this.Id = m.Id;
			this.Nombre = m.Nombre;
			this.ApPaterno = m.ApPaterno;
			this.ApMaterno = m.ApMaterno;
			this.Telefono = m.Telefono;
			this.CURP = m.CURP;

		}

	}

}
