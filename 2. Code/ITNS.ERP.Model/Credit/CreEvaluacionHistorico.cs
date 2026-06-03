using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreEvaluacionHistorico : CommonTableTrackingWithId
    {
        public CreEvaluacionHistorico()
        {
            this.EvaluacionHistoricoCelular = new HashSet<CreEvaluacionHistoricoCelGarantia>();
            this.SolicitudesCredito = new HashSet<CreSolicitud>();
            this.ClienteNombre = string.Empty;
            this.CodigoPostal = string.Empty;
            this.DirCalle = string.Empty;
            this.DirCiudad = string.Empty;
            this.DirCol = string.Empty;
            this.DirEstado = string.Empty;
            this.EvalBuro = 0;
            this.EvalCirculoCredito = 0;
            this.CalificacionBuro = 0;
            this.CalleReferencia = string.Empty;
            this.MontoAutorizado = 0;
            this.NumeroExterior = string.Empty;
            this.NumeroInterior = string.Empty;
        }

        public decimal CalificacionBuro { get; set; }
        public bool BuroInternoPersonas { get; set; }
        public bool BuroInternoCelulares { get; set; }
        public decimal MontoAutorizado { get; set; }

        public int ClienteId_FK { get; set; }
        public virtual CreCliente Cliente { get; set; }

        public int? CirculoCreditoId_FK { get; set; }
        public virtual CreCirculoCredito CirculoCredito { get; set; }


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

        public string ClienteNombre { get; set; }
        public ResultadoAprobacion? ResultadoAprobacion { get; set; }
        public RangoAsignado? RangoAsignado { get; set; }

        public string DescripcionProducto { get; set; }
        public double? RangoAsignadoValorMinimo { get; set; }
        public double? RangoAsignadoValorMaximo { get; set; }

        public TipoScoring? TipoScoring { get; set; }
        public string ModeliasId { get; set; }

        public int? WarehouseId_FK { get; set; }
        public virtual Warehouse Sucursal { get; set; }

        public int? CreditoId_FK { get; set; }
        public virtual CreCredito Credito { get; set; }


        public virtual ICollection<CreEvaluacionHistoricoCelGarantia> EvaluacionHistoricoCelular { get; set; }
        public virtual ICollection<CreSolicitud> SolicitudesCredito { get; set; }



    }

}
