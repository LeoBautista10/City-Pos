using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.ReportsCredits
{
    public class RPortafolioDetailsVM
    {
        public string Division { get; set; }
        public string Zona { get; set; }
        public string Estado { get; set; }
        public string Ciudad { get; set; }
        public string Plaza { get; set; }
        public string Sucursal { get; set; }
        public string NombreVendedor { get; set; }
        public string Estatus_Credito { get; set; }
        public string Precio_Venta { get; set; }
        public string Producto_Credito { get; set; }
        public string Tipo_Credito { get; set; }
        public int NumCredito { get; set; }
        public string Fecha_Activacion_Credito { get; set; }
        public string Fecha_Planeada_TerminacionCredito { get; set; }
        public string Monto_Autorizado { get; set; }
        public string Monto_PreAutorizado { get; set; }
        public string TotalCredito { get; set; }
        public int Plazo { get; set; }
        public string Pago_Semanal { get; set; }
        public string Interes_Anual { get; set; }
        public string Total_Capital { get; set; }
        public string Total_Interes { get; set; }
        public string Pago_Inicial { get; set; }
        public string Pago_Enganche { get; set; }
        public decimal PorcentajeEnganche { get; set; }

        public string Pago_Comisiones { get; set; }
        public string Pago_Diferencial { get; set; }
        public string Pago_Adicional { get; set; }
        public string TotalPagado { get; set; }
        public string Capital_Pagado { get; set; }
        public string Intereses_Pagados { get; set; }
        public decimal Capital_Pendiente { get; set; }
        public decimal Intereses_Pendientes { get; set; }
        public string Total_Importe_Vencido { get; set; }
        public string Capital_Vencido { get; set; }
        public string Intereses_Vencidos { get; set; }
        public int PLazos_Pagados { get; set; }
        public int Plazos_Pendientes { get; set; }
        public string CalifBuroCredito { get; set; }
        public string CalifCirculoCredito { get; set; }
        public string CalifBuro { get; set; }
        public string MarcaDispositivo { get; set; }
        public string ModeloDispositivo { get; set; }
        public string NombreCliente { get; set; }
        public string IMEI { get; set; }
        public string GeneroCliente { get; set; }
        public string ArticuloDispositivo { get; set; }
        public string CandadoDispositivo { get; set; }
        public string TelefonoCliente { get; set; }
        public string DireccionCliente { get; set; }
        public int Edad { get; set; }
        public string IMEI2 { get; set; }
        public string ClientePrimeraReferenciaNombre { get; set; }
        public string ClientePrimeraReferenciaTelefono { get; set; }
        public string ClientePrimeraReferenciaDireccion { get; set; }
        public string ClienteSegundaReferenciaNombre { get; set; }
        public string ClienteSegundaReferenciaTelefono { get; set; }
        public string ClienteSegundaReferenciaDireccion { get; set; }
        public string FechaSiguentePago { get; set; }
        public string FechaUltimoPago { get; set; }
        public string UltimoComentarioCobranza { get; set; }
        public string NombreVendedorVenta { get; set; }
        public int PlazosAtrasados { get; set; }
        public string CURPCliente { get; set; }
        public decimal TotalPendiente { get; set; }
        public string OrigenCredito { get; set; }
        public int CantidadRetrasosCredito { get; set; }
        public decimal TotalPorVencer { get; set; }
        public decimal CapitalPorVencer { get; set; }
        public decimal InteresesPorVencer { get; set; }
        public string EntregoComprabante { get; set; }
        public string VendedorCreditoActivo { get; set; }
        public string VendedorEquipoActivo { get; set; }
        public string DispositivoRAM { get; set; }
        public string DispositivoProcesador { get; set; }
        public string DispositivoPantalla { get; set; }
        public string TipoScoring { get; set; }
        public RPortafolioDetailsVM(){}
        public RPortafolioDetailsVM(RPortafolioDetailsVM rPortafolioDetails)
        {
            this.Division = rPortafolioDetails.Division;
            this.Zona = rPortafolioDetails.Zona;
            this.Estado = rPortafolioDetails.Estado;
            this.Ciudad = rPortafolioDetails.Ciudad;
            this.Plaza = rPortafolioDetails.Plaza;
            this.Sucursal = rPortafolioDetails.Sucursal;
            this.NombreVendedor = rPortafolioDetails.NombreVendedor;
            this.Estatus_Credito = rPortafolioDetails.Estatus_Credito;
            this.Precio_Venta = rPortafolioDetails.Precio_Venta;
            this.Producto_Credito = rPortafolioDetails.Producto_Credito;
            this.Tipo_Credito = rPortafolioDetails.Tipo_Credito;
            this.NumCredito = rPortafolioDetails.NumCredito;
            this.Fecha_Activacion_Credito = rPortafolioDetails.Fecha_Activacion_Credito;
            this.Fecha_Planeada_TerminacionCredito = rPortafolioDetails.Fecha_Planeada_TerminacionCredito;
            this.Monto_Autorizado = rPortafolioDetails.Monto_Autorizado;
            this.Monto_PreAutorizado = rPortafolioDetails.Monto_PreAutorizado;
            this.TotalCredito = rPortafolioDetails.TotalCredito;
            this.Plazo = rPortafolioDetails.Plazo;
            this.Pago_Semanal = rPortafolioDetails.Pago_Semanal;
            this.Interes_Anual = rPortafolioDetails.Interes_Anual;
            this.Total_Capital = rPortafolioDetails.Total_Capital;
            this.Total_Interes = rPortafolioDetails.Total_Interes;
            this.Pago_Inicial = rPortafolioDetails.Pago_Inicial;
            this.Pago_Enganche = rPortafolioDetails.Pago_Enganche;
            this.PorcentajeEnganche = rPortafolioDetails.PorcentajeEnganche;
            this.Pago_Comisiones = rPortafolioDetails.Pago_Comisiones;
            this.Pago_Diferencial = rPortafolioDetails.Pago_Diferencial;
            this.Pago_Adicional = rPortafolioDetails.Pago_Adicional;
            this.TotalPagado = rPortafolioDetails.TotalPagado;
            this.Capital_Pagado = rPortafolioDetails.Capital_Pagado;
            this.Intereses_Pagados = rPortafolioDetails.Intereses_Pagados;
            this.Capital_Pendiente = rPortafolioDetails.Capital_Pendiente;
            this.Intereses_Pendientes = rPortafolioDetails.Intereses_Pendientes;
            this.Total_Importe_Vencido = rPortafolioDetails.Total_Importe_Vencido;
            this.Capital_Vencido = rPortafolioDetails.Capital_Vencido;
            this.Intereses_Vencidos = rPortafolioDetails.Intereses_Vencidos;
            this.PLazos_Pagados = rPortafolioDetails.PLazos_Pagados;
            this.Plazos_Pendientes = rPortafolioDetails.Plazos_Pendientes;
            this.CalifBuroCredito = rPortafolioDetails.CalifBuroCredito;
            this.CalifCirculoCredito = rPortafolioDetails.CalifCirculoCredito;
            this.CalifBuro = rPortafolioDetails.CalifBuro;
            this.MarcaDispositivo = rPortafolioDetails.MarcaDispositivo;
            this.ModeloDispositivo = rPortafolioDetails.ModeloDispositivo;
            this.NombreCliente = rPortafolioDetails.NombreCliente;
            this.IMEI = rPortafolioDetails.IMEI;
            this.GeneroCliente = rPortafolioDetails.GeneroCliente;
            this.ArticuloDispositivo = rPortafolioDetails.ArticuloDispositivo;
            this.CandadoDispositivo = rPortafolioDetails.CandadoDispositivo;
            this.TelefonoCliente = rPortafolioDetails.TelefonoCliente;
            this.DireccionCliente = rPortafolioDetails.DireccionCliente;
            this.Edad = rPortafolioDetails.Edad;
            this.IMEI2 = rPortafolioDetails.IMEI2;
            this.ClientePrimeraReferenciaNombre = rPortafolioDetails.ClientePrimeraReferenciaNombre;
            this.ClientePrimeraReferenciaTelefono = rPortafolioDetails.ClientePrimeraReferenciaTelefono;
            this.ClientePrimeraReferenciaDireccion = rPortafolioDetails.ClientePrimeraReferenciaDireccion;
            this.ClienteSegundaReferenciaNombre = rPortafolioDetails.ClienteSegundaReferenciaNombre;
            this.ClienteSegundaReferenciaTelefono = rPortafolioDetails.ClienteSegundaReferenciaTelefono;
            this.ClienteSegundaReferenciaDireccion = rPortafolioDetails.ClienteSegundaReferenciaDireccion;
            this.FechaSiguentePago = rPortafolioDetails.FechaSiguentePago;
            this.FechaUltimoPago = rPortafolioDetails.FechaUltimoPago;
            this.UltimoComentarioCobranza = rPortafolioDetails.UltimoComentarioCobranza;
            this.NombreVendedorVenta = rPortafolioDetails.NombreVendedorVenta;
            this.PlazosAtrasados = rPortafolioDetails.PlazosAtrasados;
            this.CURPCliente = rPortafolioDetails.CURPCliente;
            this.TotalPendiente = rPortafolioDetails.TotalPendiente;
            this.OrigenCredito = rPortafolioDetails.OrigenCredito;
            this.CantidadRetrasosCredito = rPortafolioDetails.CantidadRetrasosCredito;
            this.TotalPorVencer = rPortafolioDetails.TotalPorVencer;
            this.CapitalPorVencer = rPortafolioDetails.CapitalPorVencer;
            this.InteresesPorVencer = rPortafolioDetails.InteresesPorVencer;
            this.EntregoComprabante = rPortafolioDetails.EntregoComprabante;
            this.VendedorCreditoActivo = rPortafolioDetails.VendedorCreditoActivo;
            this.VendedorEquipoActivo = rPortafolioDetails.VendedorEquipoActivo;
            this.DispositivoRAM = rPortafolioDetails.DispositivoRAM;
            this.DispositivoProcesador = rPortafolioDetails.DispositivoPantalla;
            this.DispositivoPantalla = rPortafolioDetails.DispositivoPantalla;
            this.TipoScoring = rPortafolioDetails.TipoScoring;

        }
    }
}
