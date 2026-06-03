using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
	public class CreLesPagoValidarCargaVM
	{
		public bool Success { get; set; } = true;
		public string FileName { get; set; } = string.Empty;
		public int TotalLines { get; set; } = 0;
		public List<CreLesPagoErrorLineaVM> ErrorLines { get; set; }
		public DataTable DataTable { get; set; }

		public CreLesPagoValidarCargaVM()
		{
			ErrorLines = new List<CreLesPagoErrorLineaVM>();

		}
	}

	public class CreLesPagoErrorLineaVM
	{
		public int ErrorLine { get; set; } = 0;
		public string ErrorColumn { get; set; } = "N/A";
		public string DataType { get; set; } = string.Empty;
		public string RawData { get; set; } = string.Empty;

	}


}
