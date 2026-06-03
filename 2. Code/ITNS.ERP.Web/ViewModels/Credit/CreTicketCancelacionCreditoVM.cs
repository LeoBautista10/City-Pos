using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using ITNSPDF;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
	public class CreTicketCancelacionCreditoVM
	{

		public string CompanyName { get; set; }
		public string CompanyAddres { get; set; }
		public string CompanyColony { get; set; }
		public string CompanyCity { get; set; }
		public string RFC { get; set; }

		public string BranchOfficeClasificationCode { get; set; }
		public string BranchOffice { get; set; }
		public string BranchOfficeCode { get; set; }
		public string BranchOfficeAddres { get; set; }
		public string BranchOfficeColony { get; set; }
		public string BranchOfficeCity { get; set; }
		public string BranchOfficePhone { get; set; }

		public string Folio { get; set; }
		public string Cat_Customer { get; set; }
		public string CreatedUserName { get; set; }
		public DateTime CreatedDate { get; set; }

		public int CreditoId { get; set; }
		public string EstatusCredito { get; set; }
		public string NombreCliente { get; set; }
		public string DatosEquipoCancelado { get; set; }
		public string FechaCancelacion { get; set; }
		public decimal MontoCredito { get; set; }
		public decimal TotalPagado { get; set; }
		public decimal SaldoPendiente { get; set; }

		public string NombreOperador { get; set; }

		public string HtmlContent { get; set; }
		public PDFResult PDFResult { get; set; }

		public CreTicketCancelacionCreditoVM() { }

	}

}
