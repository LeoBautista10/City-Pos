using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
	public class CrePlazosCreditoVM
	{
		public decimal respCreditoDisponible { get; set; }
		public decimal respEnganche { get; set; }
		public List<RespuestaPlazoVM> plazos { get; set; }
	}

	public class RespuestaPlazoVM { 
		public decimal respPlazo { get; set; }
		public decimal respPagoSemanal { get; set; }
		public decimal resptotalCredito { get; set; }
	}

}
