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
	public class CreEvaluacionHistoricoVM
	{

		public int Id { get; set; }
		public decimal CalificacionBuro { get; set; }
		public bool BuroInternoPersonas { get; set; }
		public bool BuroInternoCelulares { get; set; }
		public decimal MontoAutorizado { get; set; }
		public int ClienteId_FK { get; set; }
		public DateTime Fecha { get; set; }

		public string DirCalle { get; set; }
		public string DirCol { get; set; }
		public string DirCiudad { get; set; }
		public string DirEstado { get; set; }
		public string NumeroExterior { get; set; }
		public string NumeroInterior { get; set; }
		public string CalleReferencia { get; set; }
		public string CodigoPostal { get; set; }
		public decimal? EvalBuro { get; set; }
		public decimal? EvalCirculoCredito { get; set; }
		public string TipoCredito { get; set; }
		public string FechaActivacionCredito { get; set; }
		public string TelCliente { get; set; }

		public string ClienteNombre { get; set; }
		public int? CirculoCreditoId_FK { get; set; }

		public int? WarehouseId_FK { get; set; }
		public Warehouse Sucursal { get; set; }
		public string Division { get; set; }

		public string Zona { get; set; }
		public string Plaza { get; set; }

		public string DireccionCliente 
		{
			get {
				return string.Format("{0} {1} {2} {3} {4} {5} {6}", this.DirCalle, this.NumeroInterior, this.NumeroExterior, this.DirCol, this.DirCiudad, this.DirEstado, this.CodigoPostal);
			}
		}

		public string UserName { get; set; } = "";
		public int? CreditoId { get; set; }

		public TipoScoring? TipoScoring { get; set; }

		public RangoAsignado? RangoAsignado { get; set; }

		public string ModeliasId { get; set; } = string.Empty;


		public CreEvaluacionHistoricoVM() { }

		public CreEvaluacionHistoricoVM(CreEvaluacionHistorico m)
		{
			Id = m.Id;

			CalificacionBuro = m.CalificacionBuro;
			BuroInternoPersonas = m.BuroInternoPersonas;
			BuroInternoCelulares = m.BuroInternoCelulares;
			MontoAutorizado = m.MontoAutorizado;

			Fecha = m.Created_Date;

			ClienteId_FK = m.ClienteId_FK;
			DirCalle = m.DirCalle;
			DirCol = m.DirCol;
			DirCiudad = m.DirCiudad;
			DirEstado = m.DirEstado;

			NumeroExterior = m.NumeroExterior;
			NumeroInterior = m.NumeroInterior;
			CalleReferencia = m.CalleReferencia;
			CodigoPostal = m.CodigoPostal;

			CirculoCreditoId_FK = m.CirculoCreditoId_FK;
			TipoCredito = m.Credito?.Producto?.NombreProducto?.ToString();
			CreditoId = m.CreditoId_FK;
			FechaActivacionCredito = m.Credito?.FechaActivacionCredito?.ToString("yyyy-MM-dd");
			TelCliente = m.Cliente.Telefono;

			TipoScoring = m.TipoScoring;
			RangoAsignado = m.RangoAsignado;

			ClienteNombre = m.ClienteNombre;
			if (m.EvalBuro != null)
				EvalBuro = m.EvalBuro.Value;

			if (m.EvalCirculoCredito !=null)
				EvalCirculoCredito = m.EvalCirculoCredito.Value;

			if (m.WarehouseId_FK != null)
            {
				WarehouseId_FK = m.WarehouseId_FK;
				Sucursal = m.Sucursal;
				Division = m.Sucursal.Division.Name ?? Resource.NA;
				Zona = m.Sucursal.Zone.Name ?? Resource.NA;
				Plaza = m.Sucursal.Plaza.Name ?? Resource.NA;

			}
			
			
			ModeliasId = m.ModeliasId == null ? string.Empty : m.ModeliasId;

		}
	}

}




