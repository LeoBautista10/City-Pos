using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
	public class CreTemplatePlazosVM
	{
		public int Id { get; set; }
		public int Semanas { get; set; }
		public bool Activo { get; set; }
		public int TemplateId_FK { get; set; }
		public decimal Interes { get; set; }
		public decimal Enganche { get; set; }
		public int Created_User { get; set; }
		public DateTime Created_Date { get; set; }
		public int? Modified_User { get; set; }
		public DateTime? Modified_Date { get; set; }

		public CreTemplatePlazosVM() { }

	}

}
