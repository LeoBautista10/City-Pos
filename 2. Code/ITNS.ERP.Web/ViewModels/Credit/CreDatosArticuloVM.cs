using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.ViewModels.Credit
{
	public class CreDatosArticuloVM
	{
		public int Id { get; set; }

		public string Codigo { get; set; }
		public string Modelo { get; set; }
		public decimal PrecioVenta { get; set; } = 0;

		public int CandadoId_FK { get; set; }
		public string Candado { get; set; }
		public string SistemaOperativo { get; set; }

		public int MarcaId_FK { get; set; }
		public string Marca { get; set; }

		public string IMEI { get; set; }

	}

}
