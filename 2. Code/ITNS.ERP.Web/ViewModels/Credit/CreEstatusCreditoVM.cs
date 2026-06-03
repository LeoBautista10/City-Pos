using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
	public class CreEstatusCreditoVM 
	{
		public int Id { get; set; } = 0;
		public EstatusCredito Credito_Estatus { get; set; }
		public TipoFolioAutorizacion FolioAutorizacion_Tipo { get; set; }
		public EstatusFolioAutorizacion FolioAutorizacion_Estatus { get; set; }
		public int FolioAutorizacion_Id { get; set; } = 0;
		public bool PuedeCancelarse { get; set; } = false;
		public bool PuedeDevolverse { get; set; } = false;
		public bool PuedeCambiarse { get; set; } = false;

		public CreEstatusCreditoVM() { }

		public CreEstatusCreditoVM(CreCredito m)
		{
			this.Id = m.Id;
			this.Credito_Estatus = m.Estatus;

		}

	}

}
