using ITNS.ERP.Model.Credit;
using ITNS.ERP.Model.Credit.apis.Conekta;
using ITNS.ERP.Model.Credit.apis.ConektaEfectivo;
using ITNS.ERP.Model.Credit.apis.ConektaTarjeta;
using ITNS.ERP.Model.Credit.apis.OXXOPay;
using ITNS.ERP.Model.Credit.apis.STP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
     public class CreCredito : CommonTableTrackingWithId
    {
        public CreCredito()
        {
            this.CrePlazos = new HashSet<CrePlazos>();
            this.Pagos = new HashSet<CrePagos>();
            //this.CreComisionesProducto = new HashSet<CreProdComisiones>();
            this.CreComisiones = new HashSet<CreComisiones>();
            this.Amortizaciones = new HashSet<CreAmortizacion>();
            this.Dispositivos = new HashSet<CreDispositivo>();
            this.Accesorios = new HashSet<CreAccesorios>();
            this.LogLLamadas = new HashSet<CreLogLlamadas>();
            this.OrdenesDePago = new HashSet<CreOrdenDePago>();
            this.CancelacionesCredito = new HashSet<CreCancelacionCredito>();
            this.SolicitudesCredito = new HashSet<CreSolicitud>();
            this.CreMovimientosCapitalCreditos = new HashSet<CreMovimientosCapitalConvenio>();
            this.CreConvenioComisionTransacciones = new HashSet<CreConvenioComisionTransacciones>();
            this.CreReestructuras = new HashSet<CreReestructura>();
            this.CreEstatusCreditoLogs = new HashSet<CreEstatusCreditoLog>();
            this.CreReactivacionCreditoLog = new HashSet<CreReactivacionCreditoLog>();
            this.CreVentaCancelada = new HashSet<Cre_VentaCancelada>();
            this.AppMsgPopup = new HashSet<CreAppMsgPopup>();
            this.AppMsgToSend = new HashSet<CreAppMsgToSend>();
            this.CreConektaEfectivoOrdenesDePago = new HashSet<Cre_ConektaEfectivoOrdenDePago>();
            this.CreConektaTarjetaOrdenDePago = new HashSet<Cre_ConektaTarjetaOrdenDePago>();
            this.CreEvaluacionHistorico = new HashSet<CreEvaluacionHistorico>();
            this.CreOXXOPayTransacciones = new HashSet<Cre_OXXOPayTransacciones>();
            this.CreOXXOPayReferencias = new HashSet<Cre_OXXOPayReferencias>();
            this.CreConektaEfectivoReferencias = new HashSet<Cre_ConektaEfectivoReferencias>();
            this.CreConektaEfectivoTransacciones = new HashSet<Cre_ConektaEfectivoTransacciones>();
            this.CreConektaTarjetaTransacciones = new HashSet<Cre_ConektaTarjetaTransacciones>();
            this.CreConektaTarjetaReferencias = new HashSet<Cre_ConektaTarjetaReferencias>();

        }

        public string NombreProducto { get; set; }
        public string DescripcionProducto { get; set; }
        public decimal MontoMaximoCredito { get; set; }
        public TipoCredito TipoCredito { get; set; }
        public decimal Enagnche { get; set; }
        public decimal InteresOrdinarioAnual { get; set; }
        public decimal CalifBuroCredito { get; set; }
        public int DiasGracia { get; set; }
        public int DiasFraude { get; set; }
        public int SemanasPlazo { get; set; }
        public TipoAdquisicion Tipo { get; set; }
        public decimal ReactivacionLinea { get; set; }
        public decimal TotalCredito { get; set; }
        public decimal TotalCapital { get; set; }
        public decimal TotalIntereses { get; set; }
        public decimal CapitalPagado { get; set; }
        public decimal InteresPagado { get; set; }
        public string PathFotoEntrega { get; set; }
        public decimal MinCalifMin { get; set; }
        public decimal MinCalifMax { get; set; }
        public decimal MinCreditoMax { get; set; }
        public decimal MedCalifMin { get; set; }
        public decimal MedCalifMax { get; set; }
        public decimal MedCreditoMax { get; set; }
        public decimal AltoCalifMin { get; set; }
        public decimal AltoCalifMax { get; set; }
        public decimal AltoCreditoMax { get; set; }
        public decimal MontoPreAutorizado { get; set; }
        public DateTime FehaVigenciaPre { get; set; }
        public bool Activo { get; set; }
        public string stpClabe { get; set; }
        public EstatusCredito Estatus { get; set; }
        public string SMSCode { get; set; }
        public DateTime? VigenciaCodigoSMS { get; set; }
        public Decimal? MontoPagoInicial { get; set; }
        public Decimal? MontoPagoEnganche { get; set; } 
        public Decimal? MontoPagoComisiones { get; set; }
        public Decimal? MontoPagoDiferencial { get; set; }

        public DateTime? FechaActivacionCredito { get; set; }

        public Decimal? CalifiCirculoCredito { get; set; }
        public Decimal? CalifBuro { get; set; }
        public Decimal? PagoAdicional { get; set; }

        public ModoOperacion? ModoOperacion { get; set; }

        public OrigenCredito? OrigenCredito { get; set; }

        public Decimal? PrecioOriginalEquipo { get; set; }

        public Decimal? MontoPagoAutorizado { get; set; }

        public DateTime? VigenciaMontoPagoAutorizado { get; set; }

        public int? ConvenioId { get; set; }
        public string ConvenioNombre { get; set; }
        public int? SocioId { get; set; }
        public string SocioNombre { get; set; }
        public int? NumCambiosFechaPago { get; set; }
        public int? TemplateCreditoId_FK { get; set; }
        public CalificacionCredito? Calificacion { get; set; }
        public TipoScoring? TipoScoring { get; set; }

        public int ClienteId_FK { get; set; }
        public virtual CreCliente Cliente { get; set; }

        public int ProductoId_FK { get; set; }
        public virtual CreProducto Producto { get; set; }

        public int CompanyId_FK { get; set; }
        public virtual Company Company { get; set; }

        public int WarehouseId_FK { get; set; }
        public virtual Warehouse Warehouse { get; set; }

        public int VendedorId_FK { get; set; }
        public virtual User Vendedor { get; set; }

        public int? CirculoCreditoId_FK { get; set; }
        public virtual CreCirculoCredito CirculoCredito { get; set; }

        public int? SA_POSId_FK { get; set; }
        public virtual SA_POS SA_POS { get; set; }

        public int? RetailTypeSaleId_FK { get; set; }
        public virtual RetailTypeSale RetailTypeSale { get; set; }

        public string ClubPagoReferencia { get; set; }


        public virtual ICollection<CreComisiones> CreComisiones { get; set; }
        public virtual ICollection<CreAmortizacion> Amortizaciones { get; set; }
        public virtual ICollection<CreDispositivo> Dispositivos { get; set; }
        public virtual ICollection<CreAccesorios> Accesorios { get; set; }
        public virtual ICollection<CreLogLlamadas> LogLLamadas { get; set; }
        public virtual ICollection<CreOrdenDePago> OrdenesDePago { get; set; }
        //public virtual ICollection<CreProdComisiones> CreComisionesProducto { get; set; }
        public virtual ICollection<CrePlazos> CrePlazos{ get; set; }
        public virtual ICollection<CreCancelacionCredito> CancelacionesCredito { get; set; }

        public virtual ICollection<CreSA_POS_Credito> CreSA_POS_Credito { get; set; }

        public virtual ICollection<CrePagos> Pagos { get; set; }
        public virtual ICollection<CreSolicitud> SolicitudesCredito { get; set; }
        public virtual ICollection<Cre_STPConciliacion> CreSTPConciliacion { get; set;}
        public virtual ICollection<CreMovimientosCapitalConvenio> CreMovimientosCapitalCreditos { get; set; }
        public virtual ICollection<CreConvenioComisionTransacciones> CreConvenioComisionTransacciones { get; set; }

        public virtual ICollection<CreReestructura> CreReestructuras{ get; set; }
        public virtual ICollection<CreEstatusCreditoLog> CreEstatusCreditoLogs { get; set; }
        public virtual ICollection<CreReactivacionCreditoLog> CreReactivacionCreditoLog { get; set; }

        public virtual ICollection<Cre_VentaCancelada> CreVentaCancelada { get; set; }
        public virtual ICollection<CreAppMsgPopup> AppMsgPopup { get; set; }
        public virtual ICollection<CreAppMsgToSend> AppMsgToSend { get; set; }
        public virtual ICollection<Cre_ConektaEfectivoOrdenDePago> CreConektaEfectivoOrdenesDePago { get; set; }
        public virtual ICollection<Cre_ConektaTarjetaOrdenDePago> CreConektaTarjetaOrdenDePago { get; set; }
        public virtual ICollection<CreEvaluacionHistorico> CreEvaluacionHistorico { get; set; }
        public virtual ICollection<Cre_OXXOPayTransacciones> CreOXXOPayTransacciones { get; set; }
        public virtual ICollection<Cre_OXXOPayReferencias> CreOXXOPayReferencias { get; set; }

        public virtual ICollection<Cre_ConektaEfectivoReferencias> CreConektaEfectivoReferencias { get; set; }
        public virtual ICollection<Cre_ConektaEfectivoTransacciones> CreConektaEfectivoTransacciones { get; set; }
        public virtual ICollection<Cre_ConektaTarjetaTransacciones> CreConektaTarjetaTransacciones { get; set; }
        public virtual ICollection<Cre_ConektaTarjetaReferencias> CreConektaTarjetaReferencias { get; set; }

    }
}
