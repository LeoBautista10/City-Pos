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
	public class CreArticuloCandadoVM 
	{
		public int ArticuloId { get; set; }
		public int CandadoId { get; set; }
		public CreArticulo Articulo { get; set; }
		public CreCandado Candado { get; set; }

		public CreArticuloCandadoVM() { }

		public CreArticuloCandadoVM(CreArticulo_Candado m)
		{
			if (m!=null) {
				this.ArticuloId = m.ArticuloId;
				this.CandadoId = m.CandadoId;
				if (m.Articulo != null)
				{
					this.Articulo = m.Articulo;
				}
				if (m.Candado != null)
				{
					this.Candado = m.Candado;
				}
			}
		}

	}

}
