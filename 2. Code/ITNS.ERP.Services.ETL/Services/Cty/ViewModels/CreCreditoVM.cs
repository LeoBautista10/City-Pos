using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.ETL.Services.Cty.ViewModels
{
    public class CreCreditoVM
    {
        public CreCreditoVM(CreCredito credito,DateTime fechaProceso)
        {
            this.Id = credito.Id;
            this.NombreProducto = credito.NombreProducto;
            this.DescripcionProducto = credito.DescripcionProducto;
            this.MontoMaximoCredito = credito.MontoMaximoCredito;
            this.TipoCredito = credito.TipoCredito;
            this.Enagnche = credito.Enagnche;
            this.InteresOrdinarioAnual = credito.InteresOrdinarioAnual;
            this.CalifBuroCredito = credito.CalifBuroCredito;
            this.DiasGracia = credito.DiasGracia;
            this.DiasFraude = credito.DiasFraude;
            this.SemanasPlazo = credito.SemanasPlazo;
            this.Tipo = credito.Tipo;
            this.ReactivacionLinea = credito.ReactivacionLinea;
            this.TotalCredito = credito.TotalCredito;
            this.TotalCapital = credito.TotalCapital;
            this.TotalIntereses = credito.TotalIntereses;
            this.CapitalPagado = credito.CapitalPagado;
            this.InteresPagado = credito.InteresPagado;
            this.PathFotoEntrega = credito.PathFotoEntrega;
            this.MinCalifMin = credito.MinCalifMin;
            this.MinCalifMax = credito.MinCalifMax;
            this.MinCreditoMax = credito.MinCreditoMax;
            this.MedCalifMin = credito.MedCalifMin;
            this.MedCalifMax = credito.MedCalifMax;
            this.MedCreditoMax = credito.MedCreditoMax;
            this.AltoCalifMin = credito.AltoCalifMin;
            this.AltoCalifMax = credito.AltoCalifMax;
            this.AltoCreditoMax = credito.AltoCreditoMax;
            this.MontoPreAutorizado = credito.MontoPreAutorizado;
            this.FehaVigenciaPre = credito.FehaVigenciaPre;
            this.Activo = credito.Activo;
            this.stpClabe = credito.stpClabe;
            this.Estatus = credito.Estatus;
            this.SMSCode = credito.SMSCode;
            this.VigenciaCodigoSMS = credito.VigenciaCodigoSMS;
            this.MontoPagoInicial = credito.MontoPagoInicial;
            this.MontoPagoEnganche = credito.MontoPagoEnganche;
            this.MontoPagoComisiones = credito.MontoPagoComisiones;
            this.MontoPagoDiferencial = credito.MontoPagoDiferencial;
            this.FechaActivacionCredito = credito.FechaActivacionCredito;
            this.CalifiCirculoCredito = credito.CalifiCirculoCredito;
            this.CalifBuro = credito.CalifBuro;
            this.PagoAdicional = credito.PagoAdicional;
            this.ModoOperacion = credito.ModoOperacion;
            this.PrecioOriginalEquipo = credito.PrecioOriginalEquipo;
            this.MontoPagoAutorizado = credito.MontoPagoAutorizado;
            this.VigenciaMontoPagoAutorizado = credito.VigenciaMontoPagoAutorizado;
            this.ClienteId_FK = credito.ClienteId_FK;
            this.ProductoId_FK = credito.ProductoId_FK;
            this.CompanyId_FK = credito.CompanyId_FK;
            this.WarehouseId_FK = credito.WarehouseId_FK;
            this.VendedorId_FK = credito.VendedorId_FK;
            this.CirculoCreditoId_FK = credito.CirculoCreditoId_FK;
            this.SA_POSId_FK = credito.SA_POSId_FK;
            this.RetailTypeSaleId_FK = credito.RetailTypeSaleId_FK;
            this.ClubPagoReferencia = credito.ClubPagoReferencia;
            this.Created_User = credito.Created_User;
            this.Created_Date = credito.Created_Date;
            this.Modified_User = credito.Modified_User;
            this.Modified_Date = credito.Modified_Date;
            this.Warehouse_Name = string.Format("{0}|{1}",credito.Warehouse?.Code, credito.Warehouse?.Name);
            this.FechaProceso = fechaProceso;
        }
        public int Id { get; set; }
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
        public Decimal? PrecioOriginalEquipo { get; set; }
        public Decimal? MontoPagoAutorizado { get; set; }
        public DateTime? VigenciaMontoPagoAutorizado { get; set; }
        public int ClienteId_FK { get; set; }
        public int ProductoId_FK { get; set; }
        public int CompanyId_FK { get; set; }
        public int WarehouseId_FK { get; set; }
        public int VendedorId_FK { get; set; }
        public int? CirculoCreditoId_FK { get; set; }
        public int? SA_POSId_FK { get; set; }
        public int? RetailTypeSaleId_FK { get; set; }
        public string ClubPagoReferencia { get; set; }
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }
        public int? Modified_User { get; set; }
        public DateTime? Modified_Date { get; set; }
        public DateTime FechaProceso { get; set; }
        public string Warehouse_Name { get; set; }

    }
}
