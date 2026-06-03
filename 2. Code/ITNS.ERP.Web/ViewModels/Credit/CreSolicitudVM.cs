using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
	public class CreSolicitudVM
	{
		public int Id { get; set; }

		public int ClienteId_FK { get; set; }
		public int ProductoId_FK { get; set; }
		public int? EvaluacionHistoricoId_FK { get; set; }
		public int? CreditoId_FK { get; set; }
		public int WarehouseId_FK { get; set; }
		public int CompanyId_FK { get; set; }
		public int VendedorId_FK { get; set; }
		public string Resultado { get; set; }

		public CreClienteVM Cliente { get; set; }
		public CreProductoVM Producto { get; set; }

		public Warehouses.WarehouseVM Sucursal { get; set; }

		public CreCreditoVM Credito { get; set; }

		public int Created_User { get; set; }
		public DateTime Created_Date { get; set; }
		public int? Modified_User { get; set; }
		public DateTime? Modified_Date { get; set; }

		public string sqid { get; set; }

		public string UserName { get; set; }

		public EstatusSolicitudCredito? Estatus {get; set;}

		public CreSolicitudVM() { }

		public CreSolicitudVM(CreSolicitud m)
		{
			this.Id = m.Id;

			this.ClienteId_FK = m.ClienteId_FK;
			this.ProductoId_FK = m.ProductoId_FK;
			this.EvaluacionHistoricoId_FK = m.EvaluacionHistoricoId_FK;
			this.CreditoId_FK = m.CreditoId_FK;
			this.WarehouseId_FK = m.WarehouseId_FK;
			this.CompanyId_FK = m.CompanyId_FK;
			this.VendedorId_FK = m.VendedorId_FK;


			this.Cliente = new CreClienteVM(m.Cliente);
			this.Producto = new CreProductoVM(m.Producto);
			this.Sucursal = new Warehouses.WarehouseVM(m.Warehouse);

			if (m.Credito != null)
				this.Credito = new CreCreditoVM(m.Credito);

			if (m.Resultado != null)
				this.Resultado = m.Resultado;

			if (m.Estatus!= null)
				this.Estatus = m.Estatus;


			this.Created_Date = m.Created_Date;
			this.Created_User = m.Created_User;
			this.Modified_Date = m.Modified_Date;
			this.Modified_User = m.Modified_User;

		}

	}

}
