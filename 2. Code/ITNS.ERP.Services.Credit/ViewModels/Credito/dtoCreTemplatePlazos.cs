using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Credito
{
	public class dtoCreTemplatePlazos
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

		public dtoCreTemplatePlazos() { }

	}

}
