using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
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
	public class CreEvaluacionClienteSimpleVM
	{

		public decimal CalificacionBuro { get; set; }
		public bool BuroInternoPersonas { get; set; }
		public bool BuroInternoCelulares { get; set; }
		public decimal MontoAutorizado { get; set; }
		public int ClienteId_FK { get; set; }
		public DateTime Fecha { get; set; }

		public decimal? EvalBuro { get; set; }
		public decimal? EvalCirculoCredito { get; set; }
		public string TipoCredito { get; set; }
		public string FechaActivacionCredito { get; set; }
		public int? CirculoCreditoId_FK { get; set; }

		public int? WarehouseId_FK { get; set; }
		public string Sucursal { get; set; }

		public CreEvaluacionClienteSimpleVM() { }

		public CreEvaluacionClienteSimpleVM(CreEvaluacionHistorico m)
		{
			CalificacionBuro = m.CalificacionBuro;
			BuroInternoPersonas = m.BuroInternoPersonas;
			BuroInternoCelulares = m.BuroInternoCelulares;
			MontoAutorizado = m.MontoAutorizado;

			Fecha = m.Created_Date;

			ClienteId_FK = m.ClienteId_FK;
			CirculoCreditoId_FK = m.CirculoCreditoId_FK;
			TipoCredito = m.Cliente.Creditos?.LastOrDefault(x=>x.Activo)?.TipoCredito.ToString();
			FechaActivacionCredito = m.Cliente.Creditos?.LastOrDefault()?.FechaActivacionCredito?.ToString("yyyy-MM-dd");

			if (m.EvalBuro != null)
				EvalBuro = m.EvalBuro.Value;

			if (m.EvalCirculoCredito !=null)
				EvalCirculoCredito = m.EvalCirculoCredito.Value;

			if (m.WarehouseId_FK != null)
            {
				WarehouseId_FK = m.WarehouseId_FK;
				Sucursal = m.Sucursal.Code + " | " + m.Sucursal.Name;
			}

		}
	}

}




